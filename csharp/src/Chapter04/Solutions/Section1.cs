namespace Dsa.Chapter04.Solutions;

/// <summary>Section 4.1: the greedy idea.</summary>
public static class Section1
{
    public static Dictionary<int, int> ChangeBreakdown(
        int amount,
        IEnumerable<int> coins
    )
    {
        var breakdown = new Dictionary<int, int>();
        foreach (int coin in Greedy.GreedyChange(amount, coins))
            breakdown[coin] =
                breakdown.GetValueOrDefault(coin) + 1;
        return breakdown;
    }
}
