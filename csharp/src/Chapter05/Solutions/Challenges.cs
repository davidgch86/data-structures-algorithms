namespace Dsa.Chapter05.Solutions;

/// <summary>Chapter 5 challenges.</summary>
public static class Challenges
{
    /// <summary>
    /// Multiply two non-negative integers with three recursive
    /// products instead of four.
    /// </summary>
    public static long Karatsuba(long x, long y)
    {
        if (x < 10 || y < 10)
            return x * y;
        int half =
            Math.Max(x.ToString().Length, y.ToString().Length)
            / 2;
        long power = (long)Math.Pow(10, half);
        long highX = x / power,
            lowX = x % power;
        long highY = y / power,
            lowY = y % power;
        long high = Karatsuba(highX, highY);
        long low = Karatsuba(lowX, lowY);
        long middle =
            Karatsuba(highX + lowX, highY + lowY) - high - low;
        return high * power * power + middle * power + low;
    }
    /// <summary>
    /// Pairs i &lt; j with values[i] &gt; values[j], counted
    /// while merge sorting.
    /// </summary>
    public static long CountInversions(
        IReadOnlyList<int> values
    ) => SortCount([.. values]).Count;

    private static (List<int> Sorted, long Count) SortCount(
        List<int> items
    )
    {
        if (items.Count <= 1)
            return (items, 0);
        int middle = items.Count / 2;
        var (left, leftCount) = SortCount(items[..middle]);
        var (right, rightCount) = SortCount(items[middle..]);
        var merged = new List<int>(items.Count);
        long count = leftCount + rightCount;
        int i = 0,
            j = 0;
        while (i < left.Count && j < right.Count)
        {
            if (left[i] <= right[j])
                merged.Add(left[i++]);
            else
            {
                merged.Add(right[j++]);
                // right[j] jumps over every value left in left
                count += left.Count - i;
            }
        }
        return (
            [.. merged, .. left.Skip(i), .. right.Skip(j)],
            count
        );
    }
    /// <summary>
    /// Largest sum of a non-empty run, in one pass: O(n).
    /// </summary>
    public static int Kadane(IReadOnlyList<int> values)
    {
        int best = values[0],
            current = values[0];
        for (int i = 1; i < values.Count; i++)
        {
            // extend the run or start a new one
            current = Math.Max(values[i], current + values[i]);
            best = Math.Max(best, current);
        }
        return best;
    }
}
