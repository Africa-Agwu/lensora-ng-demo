using FluentAssertions;
using Lensora.SharedKernel.ValueObjects;
using Xunit;

namespace Lensora.UnitTests.ValueObjects;

public class MoneyTests
{
    [Fact]
    public void FromMajor_ShouldConvertToCorrectMinorUnits()
    {
        // 185,000 NGN = 18,500,000 kobo
        var money = Money.FromMajor(185000m, "NGN");

        money.AmountMinorUnits.Should().Be(18500000L);
        money.AmountMajor.Should().Be(185000m);
        money.Currency.Should().Be("NGN");
    }

    [Fact]
    public void FromMinor_ShouldSetExactMinorUnits()
    {
        var money = Money.FromMinor(18500000L, "NGN");

        money.AmountMinorUnits.Should().Be(18500000L);
        money.AmountMajor.Should().Be(185000m);
    }

    [Fact]
    public void Add_SameCurrency_ShouldReturnSum()
    {
        var a = Money.FromMajor(1000m, "NGN");
        var b = Money.FromMajor(500m, "NGN");

        var sum = a + b;

        sum.AmountMajor.Should().Be(1500m);
        sum.AmountMinorUnits.Should().Be(150000L);
        sum.Currency.Should().Be("NGN");
    }

    [Fact]
    public void Add_DifferentCurrencies_ShouldThrowInvalidOperationException()
    {
        var ngn = Money.FromMajor(1000m, "NGN");
        var usd = Money.FromMajor(10m, "USD");

        var act = () => ngn + usd;

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*different currencies*");
    }

    [Fact]
    public void Subtract_SameCurrency_ShouldReturnDifference()
    {
        var total = Money.FromMajor(1000m, "NGN");
        var deposit = Money.FromMajor(350m, "NGN");

        var balance = total - deposit;

        balance.AmountMajor.Should().Be(650m);
        balance.AmountMinorUnits.Should().Be(65000L);
    }

    [Fact]
    public void Multiply_ByDecimal_ShouldRoundToNearestIntegerMinorUnit()
    {
        var amount = Money.FromMajor(100.50m, "USD"); // 10050 cents
        var multiplied = amount * 1.5m; // 15075 cents = $150.75

        multiplied.AmountMinorUnits.Should().Be(15075L);
        multiplied.AmountMajor.Should().Be(150.75m);
    }

    [Fact]
    public void Percentage_Deposit35Percent_ShouldCalculateExactDeposit()
    {
        // ₦185,000 package with 35% deposit = ₦64,750
        var packagePrice = Money.FromMajor(185000m, "NGN");

        var deposit = packagePrice.Percentage(35m);
        var balance = packagePrice - deposit;

        deposit.AmountMajor.Should().Be(64750m);
        deposit.AmountMinorUnits.Should().Be(6475000L);
        balance.AmountMajor.Should().Be(120250m);
    }

    [Fact]
    public void Percentage_Commission12Percent_ShouldCalculateAccurateCommission()
    {
        // ₦185,000 package with 12% marketplace commission = ₦22,200
        var total = Money.FromMajor(185000m, "NGN");

        var commission = total.Percentage(12m);
        var studioEarnings = total - commission;

        commission.AmountMajor.Should().Be(22200m);
        studioEarnings.AmountMajor.Should().Be(162800m);
    }

    [Fact]
    public void ComparisonOperators_ShouldOrderAmountsCorrectly()
    {
        var a = Money.FromMajor(500m, "NGN");
        var b = Money.FromMajor(1000m, "NGN");
        var c = Money.FromMajor(500m, "NGN");

        (a < b).Should().BeTrue();
        (b > a).Should().BeTrue();
        (a <= c).Should().BeTrue();
        (a >= c).Should().BeTrue();
        (a == c).Should().BeTrue();
        (a != b).Should().BeTrue();
    }
}
