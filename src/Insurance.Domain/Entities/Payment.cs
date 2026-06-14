using Insurance.Domain.Common;
using Insurance.Domain.Enums;

namespace Insurance.Domain.Entities;

/// <summary>
/// A premium payment processed through the (mock) payment gateway.
/// </summary>
public class Payment : BaseEntity
{
    public Guid PolicyId { get; set; }
    public Policy? Policy { get; set; }

    public decimal Amount { get; set; }

    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    /// <summary>e.g. "credit_card", "promptpay" — free-form for the demo.</summary>
    public string Method { get; set; } = "credit_card";

    /// <summary>Reference returned by the gateway, used to correlate webhooks.</summary>
    public string? GatewayReference { get; set; }

    public DateTime? ProcessedAtUtc { get; set; }
}
