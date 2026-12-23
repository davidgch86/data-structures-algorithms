namespace Dsa.Chapter06.Solutions;

/// <summary>Chapter 6 challenges.</summary>
public static class Challenges
{
    /// <summary>
    /// Fewest insertions, deletions or replacements that turn a
    /// into b.
    /// </summary>
    public static int EditDistance(string a, string b)
    {
        var dist = new int[a.Length + 1, b.Length + 1];
        for (int i = 0; i <= a.Length; i++)
            dist[i, 0] = i;
        for (int j = 0; j <= b.Length; j++)
            dist[0, j] = j;
        for (int i = 1; i <= a.Length; i++)
        {
            for (int j = 1; j <= b.Length; j++)
            {
                if (a[i - 1] == b[j - 1])
                    dist[i, j] = dist[i - 1, j - 1];
                else
                    dist[i, j] =
                        1
                        + Math.Min(
                            dist[i - 1, j],
                            Math.Min(
                                dist[i, j - 1],
                                dist[i - 1, j - 1]
                            )
                        );
            }
        }
        return dist[a.Length, b.Length];
    }
    /// <summary>
    /// Length of the longest strictly increasing subsequence,
    /// O(n^2).
    /// </summary>
    public static int LongestIncreasingSubsequence(
        IReadOnlyList<int> values
    )
    {
        if (values.Count == 0)
            return 0;
        // ending[i]: longest one that ends at values[i]
        var ending = new int[values.Count];
        Array.Fill(ending, 1);
        for (int i = 0; i < values.Count; i++)
        for (int j = 0; j < i; j++)
            if (values[j] < values[i])
                ending[i] = Math.Max(ending[i], ending[j] + 1);
        return ending.Max();
    }
    /// <summary>
    /// First amount where the greedy change is not optimal,
    /// checked with a DP table.
    /// </summary>
    public static int? FirstGreedyFailureDp(
        IReadOnlyList<int> coins,
        int limit
    )
    {
        int impossible = limit + 1;
        var best = new int[limit + 1];
        Array.Fill(best, impossible);
        best[0] = 0;
        for (int value = 1; value <= limit; value++)
            foreach (int coin in coins)
                if (coin <= value)
                    best[value] = Math.Min(
                        best[value],
                        best[value - coin] + 1
                    );
        int[] descending = [.. coins.OrderDescending()];
        for (int amount = 1; amount <= limit; amount++)
        {
            if (best[amount] == impossible)
                continue;
            int rest = amount,
                count = 0;
            foreach (int coin in descending)
            {
                count += rest / coin;
                rest %= coin;
            }
            // greedy got stuck, or used too many coins
            if (rest != 0 || count != best[amount])
                return amount;
        }
        return null;
    }
}
