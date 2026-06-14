using FluentAssertions;
using Insurance.Domain.Enums;
using Insurance.Domain.Services;
using Xunit;

namespace Insurance.Application.Tests.Domain;

public class PremiumCalculatorTests
{
    [Fact]
    public void Calculate_Motor_ReturnsExpectedPremium()
    {
        // 500,000 coverage / 1,000 = 500 units * 4.5 (motor rate) = 2,250 / month
        // * 12 months * 1.2 risk = 32,400
        var premium = PremiumCalculator.Calculate(
            InsuranceProductType.Motor, coverageAmount: 500_000m, durationMonths: 12, riskFactor: 1.2m);

        premium.Should().Be(32_400.00m);
    }

    [Theory]
    [InlineData(InsuranceProductType.Health, 6.0)]
    [InlineData(InsuranceProductType.Travel, 2.0)]
    [InlineData(InsuranceProductType.Property, 3.0)]
    public void Calculate_AppliesProductBaseRate(InsuranceProductType type, double expectedMonthlyRatePerThousand)
    {
        // For 1,000 coverage over 1 month at risk 1.0 the premium equals the base rate.
        var premium = PremiumCalculator.Calculate(type, coverageAmount: 1_000m, durationMonths: 1, riskFactor: 1.0m);

        premium.Should().Be((decimal)expectedMonthlyRatePerThousand);
    }

    [Fact]
    public void Calculate_NonPositiveCoverage_Throws()
    {
        var act = () => PremiumCalculator.Calculate(InsuranceProductType.Motor, 0m, 12, 1.0m);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
