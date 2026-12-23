namespace Dsa.Chapter11.Solutions;
/// <summary>
/// Section 11.3: selection sort, with swaps and with counting.
/// </summary>
public static class Section3
{
    /// <summary>
    /// Only the first k passes of selection sort: the k
    /// smallest values, in order. O(k * n).
    /// </summary>
    public static List<T> SmallestK<T>(
        IEnumerable<T> values,
        int k
    )
        where T : IComparable<T>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(k);
        List<T> items = [.. values];
        int n = items.Count;
        for (int i = 0; i < Math.Min(k, n); i++)
        {
            int smallest = i;
            for (int j = i + 1; j < n; j++)
            {
                if (items[j].CompareTo(items[smallest]) < 0)
                    smallest = j;
            }
            (items[i], items[smallest]) = (
                items[smallest],
                items[i]
            );
        }
        return items[..Math.Min(k, n)];
    }
    /// <summary>
    /// 1-based place of each value in a ranking, with ties
    /// sharing the best place.
    /// </summary>
    public static int[] Ranks<T>(IList<T> items)
        where T : IComparable<T> =>
        [
            .. items.Select(value =>
                1
                + items.Count(other =>
                    value.CompareTo(other) < 0
                )
            ),
        ];
}
