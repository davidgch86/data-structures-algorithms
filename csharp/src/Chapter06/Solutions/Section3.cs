namespace Dsa.Chapter06.Solutions;

/// <summary>Section 6.3: the recipe, with coins.</summary>
public static class Section3
{
    /// <summary>
    /// How many different combinations of coins add up to
    /// amount (order does not matter).
    /// </summary>
    public static long CoinWays(
        int amount,
        IReadOnlyList<int> coins
    )
    {
        if (coins.Any(coin => coin <= 0))
            throw new ArgumentException(
                "Coins must be positive."
            );
        var ways = new long[amount + 1];
        ways[0] = 1;
        // coin by coin, so each combination is counted once
        foreach (int coin in coins)
        {
            for (int value = coin; value <= amount; value++)
                ways[value] += ways[value - coin];
        }
        return ways[amount];
    }
    /// <summary>
    /// The coins themselves, not only how many.
    /// </summary>
    public static List<int>? MinCoinsList(
        int amount,
        IReadOnlyList<int> coins
    )
    {
        int impossible = amount + 1;
        var best = new int[amount + 1];
        // last[v]: the coin used last to reach v
        var last = new int[amount + 1];
        Array.Fill(best, impossible);
        best[0] = 0;
        for (int value = 1; value <= amount; value++)
        {
            foreach (int coin in coins)
            {
                if (
                    coin <= value
                    && best[value - coin] + 1 < best[value]
                )
                {
                    best[value] = best[value - coin] + 1;
                    last[value] = coin;
                }
            }
        }
        if (best[amount] == impossible)
            return null;
        var result = new List<int>();
        for (int rest = amount; rest > 0; rest -= last[rest])
            result.Add(last[rest]);
        return result;
    }
}
