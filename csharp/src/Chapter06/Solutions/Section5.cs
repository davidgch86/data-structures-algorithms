namespace Dsa.Chapter06.Solutions;
/// <summary>Section 6.5: the 0/1 knapsack.</summary>
public static class Section5
{
    /// <summary>
    /// Same answer as the table, keeping only one row of
    /// capacity + 1 values.
    /// </summary>
    public static int KnapsackOneRow(
        IReadOnlyList<int> weights,
        IReadOnlyList<int> values,
        int capacity
    )
    {
        var best = new int[capacity + 1];
        for (int i = 0; i < weights.Count; i++)
        {
            // right to left: each item used once
            for (int c = capacity; c >= weights[i]; c--)
                best[c] = Math.Max(
                    best[c],
                    best[c - weights[i]] + values[i]
                );
        }
        return best[capacity];
    }
    /// <summary>
    /// Every item can be taken as many times as you want.
    /// </summary>
    public static int UnboundedKnapsack(
        IReadOnlyList<int> weights,
        IReadOnlyList<int> values,
        int capacity
    )
    {
        var best = new int[capacity + 1];
        for (int c = 1; c <= capacity; c++)
        {
            for (int i = 0; i < weights.Count; i++)
            {
                if (weights[i] <= c)
                    best[c] = Math.Max(
                        best[c],
                        best[c - weights[i]] + values[i]
                    );
            }
        }
        return best[capacity];
    }
}
