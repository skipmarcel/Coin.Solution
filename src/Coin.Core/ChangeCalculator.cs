namespace Coin.Core;

/// <summary>A bill or coin, with its value in cents.</summary>
public record Denomination(string Name, int ValueInCents);

/// <summary>How many of one denomination to hand back.</summary>
public record ChangeItem(string Denomination, int ValueInCents, int Count);

/// <summary>The change owed and the bills/coins that make it up.</summary>
public record ChangeResult(decimal Change, IReadOnlyList<ChangeItem> Breakdown);

public static class UsCurrency
{
    /// <summary>Largest first: the greedy algorithm depends on this order.</summary>
    public static readonly IReadOnlyList<Denomination> Denominations =
    [
        new("$100 bill", 10_000),
        new("$50 bill", 5_000),
        new("$20 bill", 2_000),
        new("$10 bill", 1_000),
        new("$5 bill", 500),
        new("$1 bill", 100),
        new("Quarter", 25),
        new("Dime", 10),
        new("Nickel", 5),
        new("Penny", 1),
    ];
}

/// <summary>
/// Works out change using the greedy method from the 2023 console app: take as many
/// of the largest denomination as fit, then move to the next. For US currency this
/// always gives the fewest bills and coins.
/// </summary>
public class ChangeCalculator(IReadOnlyList<Denomination> denominations)
{
    private readonly IReadOnlyList<Denomination> _denominations =
        denominations.OrderByDescending(d => d.ValueInCents).ToList();

    public ChangeCalculator() : this(UsCurrency.Denominations) { }

    /// <summary>Change for a purchase: what to give back when <paramref name="amountTendered"/> is paid toward <paramref name="amountDue"/>.</summary>
    public ChangeResult MakeChange(decimal amountDue, decimal amountTendered)
    {
        long dueCents = ToCents(amountDue, nameof(amountDue));
        long tenderedCents = ToCents(amountTendered, nameof(amountTendered));

        if (tenderedCents < dueCents)
            throw new ArgumentException(
                $"Amount tendered (${amountTendered:0.00}) is less than the amount due (${amountDue:0.00}).", nameof(amountTendered));

        return MakeChange(tenderedCents - dueCents);
    }

    /// <summary>Breaks an amount in cents into bills and coins.</summary>
    public ChangeResult MakeChange(long cents)
    {
        if (cents < 0)
            throw new ArgumentOutOfRangeException(nameof(cents), cents, "Amount cannot be negative.");

        var breakdown = new List<ChangeItem>();
        long remaining = cents;

        foreach (var denomination in _denominations)
        {
            long count = remaining / denomination.ValueInCents;
            if (count == 0) continue;

            breakdown.Add(new ChangeItem(denomination.Name, denomination.ValueInCents, checked((int)count)));
            remaining %= denomination.ValueInCents;
        }

        return new ChangeResult(cents / 100m, breakdown);
    }

    /// <summary>
    /// Money is handled as whole cents internally, which avoids rounding errors.
    /// Rejects negative amounts and fractions of a cent like 1.005.
    /// </summary>
    private static long ToCents(decimal amount, string paramName)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(paramName, amount, "Amount cannot be negative.");
        if (amount > 1_000_000m)
            throw new ArgumentOutOfRangeException(paramName, amount, "Amount is too large.");
        if (decimal.Round(amount, 2) != amount)
            throw new ArgumentException("Amount cannot have more than two decimal places.", paramName);

        return (long)(amount * 100);
    }
}
