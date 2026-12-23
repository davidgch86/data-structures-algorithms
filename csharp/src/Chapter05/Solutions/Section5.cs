namespace Dsa.Chapter05.Solutions;
/// <summary>Section 5.5: merge sort.</summary>
public static class Section5
{
    /// <summary>
    /// Stable merge sort that compares key(value) instead of
    /// the values.
    /// </summary>
    public static List<T> MergeSortBy<T>(
        IReadOnlyList<T> values,
        Func<T, int> key
    )
    {
        if (values.Count <= 1)
            return [.. values];
        int middle = values.Count / 2;
        List<T> left = MergeSortBy(
            values.Take(middle).ToList(),
            key
        );
        List<T> right = MergeSortBy(
            values.Skip(middle).ToList(),
            key
        );
        var result = new List<T>(values.Count);
        int i = 0,
            j = 0;
        while (i < left.Count && j < right.Count)
        {
            // <= keeps equal keys in order
            if (key(left[i]) <= key(right[j]))
                result.Add(left[i++]);
            else
                result.Add(right[j++]);
        }
        return [.. result, .. left.Skip(i), .. right.Skip(j)];
    }

    public static List<int> MergeThree(
        IReadOnlyList<int> a,
        IReadOnlyList<int> b,
        IReadOnlyList<int> c
    ) =>
        DivideAndConquer.Merge(DivideAndConquer.Merge(a, b), c);
}
