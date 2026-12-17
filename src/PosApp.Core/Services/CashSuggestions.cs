namespace PosApp.Core.Services;

public static class CashSuggestions
{
    private static readonly decimal[] RoundTo = [10m, 50m, 100m, 200m];

    // Likely amounts a customer hands over for a bill, e.g. 95 -> 100, 150, 200.
    // The exact amount is offered separately, so it's left out here.
    public static List<decimal> For(decimal due, int max = 3)
    {
        if (due <= 0)
            return [];

        return RoundTo
            .Select(step => Math.Ceiling(due / step) * step)
            .Where(amount => amount > due)
            .Distinct()
            .Order()
            .Take(max)
            .ToList();
    }
}
