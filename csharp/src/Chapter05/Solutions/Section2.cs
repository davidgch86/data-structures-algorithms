namespace Dsa.Chapter05.Solutions;

/// <summary>Section 5.2: recursive binary search.</summary>
public static class Section2
{
    /// <summary>
    /// Index of the FIRST copy of target in a sorted list with
    /// repeats, or -1.
    /// </summary>
    public static int FirstOccurrence(
        IReadOnlyList<int> values,
        int target
    ) => FirstOccurrence(values, target, 0, values.Count);

    private static int FirstOccurrence(
        IReadOnlyList<int> values,
        int target,
        int low,
        int high
    )
    {
        if (low >= high)
            return -1;
        int middle = low + (high - low) / 2;
        if (values[middle] < target)
            return FirstOccurrence(
                values,
                target,
                middle + 1,
                high
            );
        if (values[middle] > target)
            return FirstOccurrence(values, target, low, middle);
        // maybe there is one before
        int earlier = FirstOccurrence(
            values,
            target,
            low,
            middle
        );
        return earlier != -1 ? earlier : middle;
    }
    /// <summary>
    /// Largest whole number r with r * r &lt;= n, found with
    /// binary search.
    /// </summary>
    public static long IntegerSqrt(long n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);
        // larger roots would overflow long
        return Search(0, Math.Min(n, 3_037_000_499));

        long Search(long low, long high)
        {
            if (low == high)
                return low;
            long middle = low + (high - low + 1) / 2;
            if (middle * middle <= n)
                return Search(middle, high);
            return Search(low, middle - 1);
        }
    }
}
