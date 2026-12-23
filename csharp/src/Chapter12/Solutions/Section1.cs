namespace Dsa.Chapter12.Solutions;
/// <summary>Section 12.1: Shell sort.</summary>
public static class Section1
{
    /// <summary>
    /// Shell sort with any decreasing list of gaps ending in 1;
    /// returns the comparisons.
    /// </summary>
    public static int ShellSortWithGaps<T>(
        IList<T> items,
        IList<int> gaps
    )
        where T : IComparable<T>
    {
        if (gaps.Count == 0 || gaps[^1] != 1)
            throw new ArgumentException(
                "The last gap must be 1."
            );
        int comparisons = 0;
        foreach (int gap in gaps)
        {
            for (int i = gap; i < items.Count; i++)
            {
                T value = items[i];
                int j = i;
                while (j >= gap)
                {
                    comparisons++;
                    if (value.CompareTo(items[j - gap]) >= 0)
                        break;
                    items[j] = items[j - gap];
                    j -= gap;
                }
                items[j] = value;
            }
        }
        return comparisons;
    }
    /// <summary>
    /// Shell's original gaps: n / 2, n / 4, ..., 1.
    /// </summary>
    public static List<int> ShellGaps(int n)
    {
        var gaps = new List<int>();
        for (int gap = n / 2; gap > 0; gap /= 2)
            gaps.Add(gap);
        return gaps.Count > 0 ? gaps : [1];
    }
    /// <summary>
    /// True if every item is not smaller than the one h places
    /// before it.
    /// </summary>
    public static bool IsHSorted<T>(IList<T> items, int h)
        where T : IComparable<T>
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(h, 1);
        return Enumerable
            .Range(h, Math.Max(0, items.Count - h))
            .All(i => items[i].CompareTo(items[i - h]) >= 0);
    }
}
