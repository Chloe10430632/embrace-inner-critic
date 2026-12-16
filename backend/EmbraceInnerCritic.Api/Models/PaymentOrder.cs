namespace EmbraceInnerCritic.Api.Models;

public sealed class PaymentOrder
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = "";
    public string OrderId { get; set; } = "";
    public string? TransactionId { get; set; }
    public string? PaymentProvider { get; set; }
    public int Amount { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? PaidAt { get; set; }
    public ApplicationUser User { get; set; } = null!;
}
