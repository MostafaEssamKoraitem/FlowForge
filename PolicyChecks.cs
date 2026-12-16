static bool Rejected(decimal amount)
{
    try { PurchaseRouting.ReviewerFor(amount); }
    catch (ArgumentException) { return true; }
    return false;
}

static void Check(bool result, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(result))] string? rule = null)
{
    if (!result) throw new InvalidOperationException(rule);
}

Check(PurchaseRouting.ReviewerFor(0m) == "Purchasing");
Check(PurchaseRouting.ReviewerFor(9999.99m) == "Purchasing");
Check(PurchaseRouting.ReviewerFor(10000m) == "Purchasing");
Check(PurchaseRouting.ReviewerFor(10000.01m) == "Finance");
Check(PurchaseRouting.ReviewerFor(1000000m) == "Finance");
Check(Rejected(-1m));
Check(Rejected(10000.001m));
Console.WriteLine("7 policy checks passed");
