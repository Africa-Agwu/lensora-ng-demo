using System.Globalization;

namespace Lensora.SharedKernel.ValueObjects;

public readonly record struct Money : IComparable<Money>, IComparable
{
    public long AmountMinorUnits { get; }
    public string Currency { get; }

    public static readonly string DefaultCurrency = "NGN";

    public Money(long amountMinorUnits, string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency code cannot be empty.", nameof(currency));

        AmountMinorUnits = amountMinorUnits;
        Currency = currency.Trim().ToUpperInvariant();
    }

    public decimal AmountMajor => AmountMinorUnits / 100m;

    public static Money Zero(string currency = "NGN") => new(0, currency);

    public static Money FromMajor(decimal amountMajor, string currency = "NGN")
    {
        long minorUnits = Convert.ToInt64(Math.Round(amountMajor * 100m, MidpointRounding.AwayFromZero));
        return new Money(minorUnits, currency);
    }

    public static Money FromMinor(long amountMinorUnits, string currency = "NGN") =>
        new(amountMinorUnits, currency);

    public Money Add(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(AmountMinorUnits + other.AmountMinorUnits, Currency);
    }

    public Money Subtract(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(AmountMinorUnits - other.AmountMinorUnits, Currency);
    }

    public Money Multiply(decimal factor)
    {
        long newAmount = Convert.ToInt64(Math.Round(AmountMinorUnits * factor, MidpointRounding.AwayFromZero));
        return new Money(newAmount, Currency);
    }

    public Money Percentage(decimal percentage)
    {
        if (percentage < 0)
            throw new ArgumentOutOfRangeException(nameof(percentage), "Percentage cannot be negative.");

        return Multiply(percentage / 100m);
    }

    public static Money operator +(Money a, Money b) => a.Add(b);
    public static Money operator -(Money a, Money b) => a.Subtract(b);
    public static Money operator *(Money a, decimal b) => a.Multiply(b);
    public static Money operator *(decimal a, Money b) => b.Multiply(a);

    public static bool operator >(Money a, Money b)
    {
        a.EnsureSameCurrency(b);
        return a.AmountMinorUnits > b.AmountMinorUnits;
    }

    public static bool operator <(Money a, Money b)
    {
        a.EnsureSameCurrency(b);
        return a.AmountMinorUnits < b.AmountMinorUnits;
    }

    public static bool operator >=(Money a, Money b)
    {
        a.EnsureSameCurrency(b);
        return a.AmountMinorUnits >= b.AmountMinorUnits;
    }

    public static bool operator <=(Money a, Money b)
    {
        a.EnsureSameCurrency(b);
        return a.AmountMinorUnits <= b.AmountMinorUnits;
    }

    private void EnsureSameCurrency(Money other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException($"Cannot operate on money with different currencies: '{Currency}' and '{other.Currency}'.");
    }

    public int CompareTo(Money other)
    {
        EnsureSameCurrency(other);
        return AmountMinorUnits.CompareTo(other.AmountMinorUnits);
    }

    public int CompareTo(object? obj)
    {
        if (obj is null) return 1;
        if (obj is Money other) return CompareTo(other);
        throw new ArgumentException($"Object must be of type {nameof(Money)}");
    }

    public override string ToString()
    {
        var culture = Currency switch
        {
            "NGN" => new CultureInfo("en-NG"),
            "USD" => new CultureInfo("en-US"),
            "GBP" => new CultureInfo("en-GB"),
            "EUR" => new CultureInfo("fr-FR"),
            _ => CultureInfo.InvariantCulture
        };

        return string.Format(culture, "{0:C}", AmountMajor);
    }
}
