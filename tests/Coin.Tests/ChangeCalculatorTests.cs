using Coin.Core;

namespace Coin.Tests;

[TestClass]
public class ChangeCalculatorTests
{
    private readonly ChangeCalculator _calculator = new();

    private static int CountOf(ChangeResult result, string denomination) =>
        result.Breakdown.SingleOrDefault(i => i.Denomination == denomination)?.Count ?? 0;

    // ---- The original 2023 cases: 5, 10 and 25 cents ----

    [TestMethod]
    [DataRow(5, "Nickel")]
    [DataRow(10, "Dime")]
    [DataRow(25, "Quarter")]
    public void SingleCoinAmounts_ReturnOneCoin(int cents, string expectedCoin)
    {
        var result = _calculator.MakeChange(cents);

        Assert.AreEqual(1, result.Breakdown.Count);
        Assert.AreEqual(1, CountOf(result, expectedCoin));
    }

    [TestMethod]
    public void MixedAmount_UsesFewestCoins()
    {
        var result = _calculator.MakeChange(94); // 3 quarters, 1 dime, 1 nickel, 4 pennies

        Assert.AreEqual(3, CountOf(result, "Quarter"));
        Assert.AreEqual(1, CountOf(result, "Dime"));
        Assert.AreEqual(1, CountOf(result, "Nickel"));
        Assert.AreEqual(4, CountOf(result, "Penny"));
        Assert.AreEqual(0.94m, result.Change);
    }

    [TestMethod]
    public void Purchase_ReturnsBillsAndCoins()
    {
        var result = _calculator.MakeChange(amountDue: 13.35m, amountTendered: 50.00m); // $36.65

        Assert.AreEqual(36.65m, result.Change);
        Assert.AreEqual(1, CountOf(result, "$20 bill"));
        Assert.AreEqual(1, CountOf(result, "$10 bill"));
        Assert.AreEqual(1, CountOf(result, "$5 bill"));
        Assert.AreEqual(1, CountOf(result, "$1 bill"));
        Assert.AreEqual(2, CountOf(result, "Quarter"));
        Assert.AreEqual(1, CountOf(result, "Dime"));
        Assert.AreEqual(1, CountOf(result, "Nickel"));
    }

    [TestMethod]
    public void ExactPayment_ReturnsNoChange()
    {
        var result = _calculator.MakeChange(10.00m, 10.00m);

        Assert.AreEqual(0m, result.Change);
        Assert.AreEqual(0, result.Breakdown.Count);
    }

    // ---- Defensive checks ----

    [TestMethod]
    public void Underpayment_IsRejected()
    {
        Assert.ThrowsExactly<ArgumentException>(() => _calculator.MakeChange(10.00m, 5.00m));
    }

    [TestMethod]
    public void FractionsOfACent_AreRejected()
    {
        Assert.ThrowsExactly<ArgumentException>(() => _calculator.MakeChange(1.005m, 2.00m));
    }

    [TestMethod]
    public void NegativeAmounts_AreRejected()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _calculator.MakeChange(-1));
    }
}
