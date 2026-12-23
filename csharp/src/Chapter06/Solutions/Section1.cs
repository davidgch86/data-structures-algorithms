namespace Dsa.Chapter06.Solutions;

/// <summary>Section 6.1: memoization.</summary>
public static class Section1
{
    /// <summary>
    /// Ways to climb n steps taking 1 or 2 steps at a time.
    /// </summary>
    public static long ClimbStairs(int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        return ClimbStairs(n, []);
    }

    private static long ClimbStairs(
        int n,
        Dictionary<int, long> memo
    )
    {
        if (n <= 1)
            return 1;
        if (!memo.TryGetValue(n, out long ways))
        {
            ways =
                ClimbStairs(n - 1, memo)
                + ClimbStairs(n - 2, memo);
            memo[n] = ways;
        }
        return ways;
    }
    /// <summary>
    /// 0, 0, 1, 1, 2, 4, 7, 13, ...: each value is the sum of
    /// the three before it.
    /// </summary>
    public static long Tribonacci(int n) => Tribonacci(n, []);

    private static long Tribonacci(
        int n,
        Dictionary<int, long> memo
    )
    {
        if (n < 2)
            return 0;
        if (n == 2)
            return 1;
        if (!memo.TryGetValue(n, out long value))
        {
            value =
                Tribonacci(n - 1, memo)
                + Tribonacci(n - 2, memo)
                + Tribonacci(n - 3, memo);
            memo[n] = value;
        }
        return value;
    }
}
