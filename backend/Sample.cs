internal static class Sample
{
    public static string[] Run()
    {
        decimal[] amounts = [10000m, 10000.01m];
        return amounts.Select(amount => FormattableString.Invariant(
            $"{amount:0.00} SAR → {PurchaseRouting.ReviewerFor(amount)}")).ToArray();
    }
}

internal static class PurchaseRouting
{
    public static string ReviewerFor(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        if (decimal.Round(amount, 2) != amount)
            throw new ArgumentException("Expected whole halalas.", nameof(amount));

        return amount > 10000m ? "Finance" : "Purchasing";
    }
}
