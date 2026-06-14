using Insurance.Domain.Enums;

namespace Insurance.Domain.Services;

/// <summary>
/// Pure, dependency-free premium calculation. Living in the domain keeps the
/// pricing rules testable in isolation and free of any framework concerns.
/// </summary>
public static class PremiumCalculator
{
    // Base monthly rate charged per 1,000 units of coverage, per product line.
    private static decimal BaseMonthlyRatePerThousand(InsuranceProductType type) => type switch
    {
        InsuranceProductType.Motor => 4.5m,
        InsuranceProductType.Health => 6.0m,
        InsuranceProductType.Travel => 2.0m,
        InsuranceProductType.Property => 3.0m,
        _ => 5.0m
    };

    /// <summary>
    /// Calculates the gross premium for a quote.
    /// </summary>
    /// <param name="type">Product line being quoted.</param>
    /// <param name="coverageAmount">Sum insured.</param>
    /// <param name="durationMonths">Coverage period in months.</param>
    /// <param name="riskFactor">Multiplier (1.0 = average risk; &gt;1 raises the premium).</param>
    public static decimal Calculate(
        InsuranceProductType type,
        decimal coverageAmount,
        int durationMonths,
        decimal riskFactor)
    {
        if (coverageAmount <= 0) throw new ArgumentOutOfRangeException(nameof(coverageAmount));
        if (durationMonths <= 0) throw new ArgumentOutOfRangeException(nameof(durationMonths));
        if (riskFactor <= 0) throw new ArgumentOutOfRangeException(nameof(riskFactor));

        var monthlyPremium = (coverageAmount / 1000m) * BaseMonthlyRatePerThousand(type);
        var gross = monthlyPremium * durationMonths * riskFactor;
        return Math.Round(gross, 2, MidpointRounding.AwayFromZero);
    }
}
