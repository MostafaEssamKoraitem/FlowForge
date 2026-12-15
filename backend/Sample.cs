internal static class Sample
{
    public static string[] Run()
    {
        decimal[] amounts = [10000m, 10000.01m];
        return amounts.Select(amount => FormattableString.Invariant(
            $"{amount:0.00} SAR → {(amount > 10000m ? "Finance" : "Purchasing")}")).ToArray();
    }
}
