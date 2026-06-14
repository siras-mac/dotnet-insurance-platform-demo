using Insurance.Domain.Common;
using Insurance.Domain.Enums;

namespace Insurance.Domain.Entities;

/// <summary>
/// An issued insurance policy. Created from an accepted <see cref="Quote"/> and
/// activated once its first <see cref="Payment"/> succeeds.
/// </summary>
public class Policy : BaseEntity
{
    public string PolicyNumber { get; set; } = string.Empty;

    public Guid QuoteId { get; set; }
    public Quote? Quote { get; set; }

    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public Guid AgentId { get; set; }
    public Agent? Agent { get; set; }

    public InsuranceProductType ProductType { get; set; }

    public decimal CoverageAmount { get; set; }

    public decimal Premium { get; set; }

    public PolicyStatus Status { get; set; } = PolicyStatus.PendingPayment;

    public DateTime StartDateUtc { get; set; }

    public DateTime EndDateUtc { get; set; }

    public DateTime IssuedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
