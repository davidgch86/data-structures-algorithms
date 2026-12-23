namespace Dsa.Chapter13.Solutions;

/// <summary>Section 13.2: binary search.</summary>
public static class Section2
{
    /// <summary>
    /// How many times target appears in a sorted list, in O(log
    /// n).
    /// </summary>
    public static int CountOccurrences(
        IList<int> items,
        int target
    )
    {
        // int.MaxValue + 1 would overflow; nothing is larger
        int end = target == int.MaxValue
            ? items.Count
            : Searching.LowerBound(items, target + 1);
        return end - Searching.LowerBound(items, target);
    }
    /// <summary>
    /// Largest r with r * r &lt;= n, searching the answer
    /// instead of a list.
    /// </summary>
    public static long IntegerSqrt(long n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        // the square of high must fit in a long
        long low = 0,
            high = Math.Min(n, 3_037_000_499);
        while (low < high)
        {
            // round up so the range always shrinks
            long mid = low + (high - low + 1) / 2;
            if (mid * mid <= n)
                low = mid;
            else
                high = mid - 1;
        }
        return low;
    }
}
