namespace Dsa.Chapter06.Solutions;

/// <summary>Section 6.2: tabulation.</summary>
public static class Section2
{
    public static long ClimbStairsTable(int n)
    {
        var ways = new long[n + 1];
        Array.Fill(ways, 1);
        for (int i = 2; i <= n; i++)
            ways[i] = ways[i - 1] + ways[i - 2];
        return ways[n];
    }

    /// <summary>
    /// Largest sum of values with no two neighbors taken (all
    /// values non-negative).
    /// </summary>
    public static int MaxNonAdjacentSum(IEnumerable<int> values)
    {
        // best sums that take / skip the previous value
        int take = 0,
            skip = 0;
        foreach (int value in values)
            (take, skip) = (skip + value, Math.Max(take, skip));
        return Math.Max(take, skip);
    }
}
