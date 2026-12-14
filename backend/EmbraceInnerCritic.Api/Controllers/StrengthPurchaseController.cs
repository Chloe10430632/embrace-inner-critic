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
    IHttpClientFactory httpClientFactory) : ControllerBase
{
    private const int Price = 50;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException();
    private string SandboxUrl => "https://sandbox-api-pay.line.me";
    private string FrontendBaseUrl => (configuration["Frontend:BaseUrl"] ?? "http://localhost:3000").TrimEnd('/');
    private bool SimulationEnabled => configuration.GetValue<bool>("LinePay:EnableSimulation")
        && (environment.IsDevelopment() || environment.IsStaging());

    [HttpGet]
    public async Task<IActionResult> Status()
    {
        var user = await database.Users.Where(user => user.Id == UserId)
            .Select(user => new { user.StrengthsPurchasedAt, user.StrengthEntryCount }).SingleOrDefaultAsync();
        if (user is null) return Unauthorized();
        return Ok(new { purchased = user.StrengthsPurchasedAt != null, user.StrengthsPurchasedAt,
            entryCount = user.StrengthEntryCount, freeLimit = 10,
            canSimulate = SimulationEnabled });
    }

    [HttpPost("request")]
    public async Task<IActionResult> RequestPayment()
    {
        if (!CredentialsReady()) return StatusCode(503, new { error = "LINE Pay Sandbox 尚未設定金鑰。" });
        var user = await database.Users.SingleOrDefaultAsync(item => item.Id == UserId);
        if (user is null) return Unauthorized();
        if (user.StrengthsPurchasedAt is not null) return Conflict(new { error = "此帳號已解鎖。" });

        var orderId = $"ST_{Guid.NewGuid():N}";
        database.PaymentOrders.Add(new PaymentOrder { Id = Guid.NewGuid(), UserId = UserId, OrderId = orderId,
            Amount = Price, CreatedAt = DateTimeOffset.UtcNow });
        await database.SaveChangesAsync();

        var apiBaseUrl = $"{Request.Scheme}://{Request.Host}";
        var body = new
        {
            amount = Price, currency = "TWD", orderId,
            packages = new[] { new { id = "strengths", amount = Price, name = "看見我的力量永久解鎖", products = new[] { new { name = "看見我的力量", quantity = 1, price = Price } } } },
            redirectUrls = new { confirmUrl = $"{apiBaseUrl}/api/strength-purchase/confirm?orderId={Uri.EscapeDataString(orderId)}", cancelUrl = $"{FrontendBaseUrl}/strengths?payment=cancelled" },
            options = new { payment = new { capture = true } }
        };
        var response = await SendLinePay("POST", "/v4/payments/request", body);
        if (response is null) return StatusCode(502, new { error = "LINE Pay Sandbox 暫時無法連線。" });
        using var json = JsonDocument.Parse(response);
        if (json.RootElement.GetProperty("returnCode").GetString() != "0000") return StatusCode(502, new { error = "LINE Pay 未能建立付款，請稍後重試。" });
        var info = json.RootElement.GetProperty("info");
        var transactionId = info.GetProperty("transactionId").ToString();
        var paymentUrl = info.GetProperty("paymentUrl").GetProperty("web").GetString();
        var order = await database.PaymentOrders.SingleAsync(item => item.OrderId == orderId);
        order.TransactionId = transactionId;
        await database.SaveChangesAsync();
        return Ok(new { paymentUrl });
    }

    [HttpGet("confirm")]
    [AllowAnonymous]
    public async Task<IActionResult> Confirm([FromQuery] string transactionId, [FromQuery] string orderId)
    {
        var order = await database.PaymentOrders.SingleOrDefaultAsync(item => item.OrderId == orderId && item.TransactionId == transactionId);
        if (order is null || order.Status == "Cancelled") return BadRequest("找不到有效的付款訂單。");
        if (order.CreatedAt < DateTimeOffset.UtcNow.AddMinutes(-30)) return BadRequest("付款連結已逾時，請返回網站重新開始。");
        if (order.Status != "Paid")
        {
            if (!CredentialsReady()) return StatusCode(503, "LINE Pay Sandbox 尚未設定。");
            var response = await SendLinePay("POST", $"/v4/payments/{Uri.EscapeDataString(transactionId)}/confirm", new { amount = order.Amount, currency = "TWD" });
            if (response is null) return StatusCode(502, "LINE Pay 確認付款失敗，請返回網站重試。");
            using var json = JsonDocument.Parse(response);
            if (json.RootElement.GetProperty("returnCode").GetString() != "0000") return BadRequest("LINE Pay 尚未確認付款。");
            if (!json.RootElement.GetProperty("info").GetProperty("orderId").GetString()?.Equals(orderId, StringComparison.Ordinal) ?? true)
                return BadRequest("LINE Pay 訂單資訊不符。");

            await using var transaction = await database.Database.BeginTransactionAsync();
            var current = await database.PaymentOrders.SingleAsync(item => item.Id == order.Id);
            if (current.Status != "Paid")
            {
                current.Status = "Paid";
                current.PaidAt = DateTimeOffset.UtcNow;
                var buyer = await database.Users.SingleAsync(item => item.Id == current.UserId);
                buyer.StrengthsPurchasedAt ??= current.PaidAt;
                await database.SaveChangesAsync();
            }
            await transaction.CommitAsync();
        }
        return Redirect($"{FrontendBaseUrl}/strengths?payment=success");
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

    private string? ChannelId => configuration["Authentication:LinePay:ChannelId"] ?? configuration["LinePay:ChannelId"];
    private string? ChannelSecret => configuration["Authentication:LinePay:ChannelSecret"] ?? configuration["LinePay:ChannelSecret"];
    private bool CredentialsReady() =>
        !string.IsNullOrWhiteSpace(ChannelId) && !string.IsNullOrWhiteSpace(ChannelSecret);

    private async Task<string?> SendLinePay(string method, string path, object body)
    {
        var json = JsonSerializer.Serialize(body);
        var nonce = Guid.NewGuid().ToString("N");
        var signatureInput = ChannelSecret + path + json + nonce;
        var signature = Convert.ToBase64String(HMACSHA256.HashData(Encoding.UTF8.GetBytes(ChannelSecret!), Encoding.UTF8.GetBytes(signatureInput)));
        using var request = new HttpRequestMessage(new HttpMethod(method), SandboxUrl + path)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
        request.Headers.Add("X-LINE-ChannelId", ChannelId);
        request.Headers.Add("X-LINE-Authorization-Nonce", nonce);
        request.Headers.Add("X-LINE-Authorization", signature);
        using var response = await httpClientFactory.CreateClient("LinePay").SendAsync(request, HttpContext.RequestAborted);
        return response.IsSuccessStatusCode ? await response.Content.ReadAsStringAsync(HttpContext.RequestAborted) : null;
    }
}
