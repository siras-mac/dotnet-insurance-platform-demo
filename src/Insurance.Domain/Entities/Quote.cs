using Insurance.Domain.Common;
using Insurance.Domain.Enums;

namespace Insurance.Domain.Entities;

/// <summary>
/// A priced offer for a prospective policy. The premium is computed by
/// <see cref="Services.PremiumCalculator"/> when the quote is created.
/// </summary>
public class Quote : BaseEntity
{
    public string QuoteNumber { get; set; } = string.Empty;

    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public Guid AgentId { get; set; }
    public Agent? Agent { get; set; }

    public InsuranceProductType ProductType { get; set; }

    public decimal CoverageAmount { get; set; }

    public int DurationMonths { get; set; }

    /// <summary>Underwriting multiplier (1.0 = average risk).</summary>
    public decimal RiskFactor { get; set; } = 1.0m;

    public decimal Premium { get; set; }

    public QuoteStatus Status { get; set; } = QuoteStatus.Quoted;

    public DateTime ExpiresAtUtc { get; set; } = DateTime.UtcNow.AddDays(30);
}
