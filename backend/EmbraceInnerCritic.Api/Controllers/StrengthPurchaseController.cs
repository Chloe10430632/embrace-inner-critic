using System.Globalization;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using EmbraceInnerCritic.Api.Data;
using EmbraceInnerCritic.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmbraceInnerCritic.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/strength-purchase")]
public sealed class StrengthPurchaseController(
    ApplicationDbContext database,
    IConfiguration configuration,
    IWebHostEnvironment environment,
    ILogger<StrengthPurchaseController> logger) : ControllerBase
{
    private const int Price = 50;
    private const string Version = "2.3";
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException();
    private string FrontendBaseUrl => (configuration["Frontend:BaseUrl"] ?? "http://localhost:3000").TrimEnd('/');
    private bool SimulationEnabled => configuration.GetValue<bool>("NewebPay:EnableSimulation")
        && (environment.IsDevelopment() || environment.IsStaging());
    private bool CredentialsReady => !string.IsNullOrWhiteSpace(configuration["NewebPay:MerchantId"])
        && !string.IsNullOrWhiteSpace(configuration["NewebPay:HashKey"])
        && !string.IsNullOrWhiteSpace(configuration["NewebPay:HashIv"]);

    [HttpGet]
    public async Task<IActionResult> Status()
    {
        var user = await database.Users.Where(user => user.Id == UserId)
            .Select(user => new { user.StrengthsPurchasedAt, user.StrengthEntryCount }).SingleOrDefaultAsync();
        if (user is null) return Unauthorized();
        return Ok(new { purchased = user.StrengthsPurchasedAt != null, user.StrengthsPurchasedAt,
            entryCount = user.StrengthEntryCount, freeLimit = 10,
            canSimulate = SimulationEnabled, canPurchase = CredentialsReady });
    }

    [HttpPost("request")]
    public async Task<IActionResult> RequestPayment()
    {
        if (!CredentialsReady) return StatusCode(503, new { error = "藍新金流尚未設定商店憑證。" });
        var user = await database.Users.SingleOrDefaultAsync(item => item.Id == UserId);
        if (user is null) return Unauthorized();
        if (user.StrengthsPurchasedAt is not null) return Conflict(new { error = "此帳號已解鎖。" });

        var orderId = $"ST_{Guid.NewGuid():N}"[..30];
        database.PaymentOrders.Add(new PaymentOrder { Id = Guid.NewGuid(), UserId = UserId, OrderId = orderId,
            Amount = Price, CreatedAt = DateTimeOffset.UtcNow, PaymentProvider = "NewebPay" });
        await database.SaveChangesAsync();

        var apiBaseUrl = (configuration["NewebPay:CallbackBaseUrl"] ?? $"{Request.Scheme}://{Request.Host}").TrimEnd('/');
        var fields = new Dictionary<string, string>
        {
            ["MerchantID"] = configuration["NewebPay:MerchantId"]!,
            ["RespondType"] = "JSON",
            ["TimeStamp"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture),
            ["Version"] = Version,
            ["LangType"] = "zh-tw",
            ["MerchantOrderNo"] = orderId,
            ["Amt"] = Price.ToString(CultureInfo.InvariantCulture),
            ["ItemDesc"] = "看見我的力量永久解鎖",
            ["Email"] = user.Email ?? "",
            ["NotifyURL"] = $"{apiBaseUrl}/api/strength-purchase/notify",
            ["ReturnURL"] = $"{apiBaseUrl}/api/strength-purchase/return",
            ["ClientBackURL"] = $"{FrontendBaseUrl}/strengths?payment=cancelled"
        };
        var tradeData = string.Join("&", fields.Select(field =>
            $"{WebUtility.UrlEncode(field.Key)}={WebUtility.UrlEncode(field.Value)}"));
        var tradeInfo = Encrypt(tradeData);
        var hashKey = configuration["NewebPay:HashKey"]!;
        var hashIv = configuration["NewebPay:HashIv"]!;
        var tradeSha = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
            $"HashKey={hashKey}&{tradeInfo}&HashIV={hashIv}")));

        return Ok(new { paymentUrl = configuration.GetValue<bool>("NewebPay:UseTestEnvironment")
                ? "https://ccore.newebpay.com/MPG/mpg_gateway"
                : "https://core.newebpay.com/MPG/mpg_gateway",
            fields = new Dictionary<string, string>
            {
                ["MerchantID"] = configuration["NewebPay:MerchantId"]!,
                ["TradeInfo"] = tradeInfo,
                ["TradeSha"] = tradeSha,
                ["Version"] = Version,
                ["EncryptType"] = "0"
            } });
    }

    [HttpPost("notify")]
    [AllowAnonymous]
    [IgnoreAntiforgeryToken]
    [Consumes("application/x-www-form-urlencoded")]
    public async Task<IActionResult> Notify([FromForm] string MerchantID, [FromForm] string TradeInfo,
        [FromForm] string TradeSha)
    {
        logger.LogInformation("Payment notification received.");
        var outcome = await ProcessNewebPayCallbackAsync(MerchantID, TradeInfo, TradeSha);
        return outcome is CallbackOutcome.Invalid ? BadRequest() : Ok("0|OK");
    }

    [HttpPost("return")]
    [AllowAnonymous]
    [IgnoreAntiforgeryToken]
    [Consumes("application/x-www-form-urlencoded")]
    public async Task<IActionResult> Return([FromForm] string? MerchantID, [FromForm] string? TradeInfo,
        [FromForm] string? TradeSha)
    {
        var outcome = await ProcessNewebPayCallbackAsync(MerchantID, TradeInfo, TradeSha);
        var paymentQuery = outcome switch
        {
            CallbackOutcome.Paid => "success",
            CallbackOutcome.Failed => "failed",
            _ => "pending"
        };
        logger.LogInformation("Payment browser return redirected to /strengths with payment={PaymentQuery}.", paymentQuery);
        return Redirect($"{FrontendBaseUrl}/strengths?payment={paymentQuery}");
    }

    private enum CallbackOutcome { Invalid, Failed, Paid }

    private async Task<CallbackOutcome> ProcessNewebPayCallbackAsync(string? merchantId, string? tradeInfo, string? tradeSha)
    {
        if (!CredentialsReady)
        {
            logger.LogWarning("Payment callback rejected: NewebPay credentials are not configured.");
            return CallbackOutcome.Invalid;
        }

        if (string.IsNullOrWhiteSpace(merchantId)
            || string.IsNullOrWhiteSpace(tradeInfo)
            || string.IsNullOrWhiteSpace(tradeSha))
        {
            var formKeys = Request.HasFormContentType ? string.Join(", ", Request.Form.Keys) : "(no form)";
            logger.LogWarning(
                "Payment callback rejected: missing form fields (hasMerchantId={HasMerchantId}, hasTradeInfo={HasTradeInfo}, hasTradeSha={HasTradeSha}, formKeys=[{FormKeys}]).",
                !string.IsNullOrWhiteSpace(merchantId),
                !string.IsNullOrWhiteSpace(tradeInfo),
                !string.IsNullOrWhiteSpace(tradeSha),
                formKeys);
            return CallbackOutcome.Invalid;
        }

        if (!string.Equals(merchantId, configuration["NewebPay:MerchantId"], StringComparison.Ordinal))
        {
            logger.LogWarning("Payment callback rejected: MerchantID mismatch.");
            return CallbackOutcome.Invalid;
        }

        if (!IsValidTradeSha(tradeInfo, tradeSha))
        {
            logger.LogWarning("Payment callback rejected: TradeSha validation failed.");
            return CallbackOutcome.Invalid;
        }

        JsonDocument result;
        try { result = JsonDocument.Parse(Decrypt(tradeInfo)); }
        catch (Exception exception) when (exception is CryptographicException or FormatException or JsonException)
        {
            logger.LogWarning("Payment callback rejected: decrypt/parse failed ({ExceptionType}: {Message}).", exception.GetType().Name, exception.Message);
            return CallbackOutcome.Invalid;
        }

        using (result)
        {
            var root = result.RootElement;
            if (!root.TryGetProperty("Status", out var status) || status.GetString() != "SUCCESS")
            {
                logger.LogWarning("Payment callback returned non-SUCCESS status.");
                return CallbackOutcome.Failed;
            }

            // NewebPay MPG RespondType=JSON places transaction details inside "Result".
            if (!root.TryGetProperty("Result", out var payload) || payload.ValueKind != JsonValueKind.Object)
                payload = root;

            if (!payload.TryGetProperty("MerchantOrderNo", out var orderIdElement)
                || !payload.TryGetProperty("Amt", out var amountElement))
            {
                logger.LogWarning("Payment callback did not contain the expected payment fields.");
                return CallbackOutcome.Invalid;
            }

            var orderId = orderIdElement.GetString();
            var amount = amountElement.ValueKind switch
            {
                JsonValueKind.Number when amountElement.TryGetInt32(out var parsedAmount) => parsedAmount,
                JsonValueKind.String when int.TryParse(amountElement.GetString(), out var parsedAmount) => parsedAmount,
                _ => -1
            };
            var tradeNo = payload.TryGetProperty("TradeNo", out var tradeNoElement)
                ? tradeNoElement.GetString()
                : null;

            var order = await database.PaymentOrders.SingleOrDefaultAsync(item => item.OrderId == orderId
                && item.PaymentProvider == "NewebPay");
            if (order is null)
            {
                logger.LogWarning("Payment callback rejected: order {OrderId} not found.", orderId);
                return CallbackOutcome.Invalid;
            }

            if (order.Amount != amount)
            {
                logger.LogWarning("Payment callback rejected: amount mismatch for {OrderId} (expected={Expected}, actual={Actual}).", orderId, order.Amount, amount);
                return CallbackOutcome.Invalid;
            }

            await using var transaction = await database.Database.BeginTransactionAsync();
            var current = await database.PaymentOrders.SingleAsync(item => item.Id == order.Id);
            if (current.Status != "Paid")
            {
                current.Status = "Paid";
                current.PaidAt = DateTimeOffset.UtcNow;
                if (!string.IsNullOrWhiteSpace(tradeNo))
                    current.TransactionId = tradeNo;
                var buyer = await database.Users.SingleAsync(item => item.Id == current.UserId);
                buyer.StrengthsPurchasedAt ??= current.PaidAt;
                await database.SaveChangesAsync();
            }
            await transaction.CommitAsync();
            logger.LogInformation("Payment callback processing completed for {OrderId}.", orderId);
            return CallbackOutcome.Paid;
        }
    }

    [HttpPost("simulation")]
    public async Task<IActionResult> SimulatePurchase()
    {
        if (!SimulationEnabled) return NotFound();
        var user = await database.Users.SingleOrDefaultAsync(item => item.Id == UserId);
        if (user is null) return Unauthorized();
        user.StrengthsPurchasedAt = user.StrengthsPurchasedAt is null ? DateTimeOffset.UtcNow : null;
        await database.SaveChangesAsync();
        return Ok(new { purchased = user.StrengthsPurchasedAt is not null });
    }

    private bool IsValidTradeSha(string tradeInfo, string tradeSha)
    {
        var hashKey = configuration["NewebPay:HashKey"]!;
        var hashIv = configuration["NewebPay:HashIv"]!;
        var expected = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
            $"HashKey={hashKey}&{tradeInfo}&HashIV={hashIv}")));
        try
        {
            var supplied = Convert.FromHexString(tradeSha);
            return CryptographicOperations.FixedTimeEquals(Convert.FromHexString(expected), supplied);
        }
        catch (FormatException) { return false; }
    }

    private string Encrypt(string plaintext)
    {
        var key = Encoding.UTF8.GetBytes(configuration["NewebPay:HashKey"]!);
        var iv = Encoding.UTF8.GetBytes(configuration["NewebPay:HashIv"]!);
        using var aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        using var encryptor = aes.CreateEncryptor();
        var bytes = Encoding.UTF8.GetBytes(plaintext);
        return Convert.ToHexString(encryptor.TransformFinalBlock(bytes, 0, bytes.Length)).ToLowerInvariant();
    }

    private string Decrypt(string ciphertext)
    {
        var key = Encoding.UTF8.GetBytes(configuration["NewebPay:HashKey"]!);
        var iv = Encoding.UTF8.GetBytes(configuration["NewebPay:HashIv"]!);
        var bytes = Convert.FromHexString(ciphertext);
        using var aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.None;
        using var decryptor = aes.CreateDecryptor();
        var plainBytes = decryptor.TransformFinalBlock(bytes, 0, bytes.Length);
        return Encoding.UTF8.GetString(RemoveNewebPayPadding(plainBytes));
    }

    private static ReadOnlySpan<byte> RemoveNewebPayPadding(byte[] data)
    {
        if (data.Length == 0)
            return data;

        // NewebPay sometimes applies 32-byte PKCS7-like padding (pad value 1..32),
        // which fails .NET's strict 16-byte AES PaddingMode.PKCS7 check.
        var padLength = data[^1];
        if (padLength >= 1 && padLength <= 32 && padLength <= data.Length)
        {
            var isValidRepeatedPad = true;
            for (var i = data.Length - padLength; i < data.Length; i++)
            {
                if (data[i] != padLength)
                {
                    isValidRepeatedPad = false;
                    break;
                }
            }
            if (isValidRepeatedPad)
                return data.AsSpan(0, data.Length - padLength);
        }

        // Fallback: strip trailing null bytes (zero padding) if present.
        var end = data.Length;
        while (end > 0 && data[end - 1] == 0)
            end--;
        return data.AsSpan(0, end);
    }
}
