namespace Dsa.Chapter12.Solutions;

/// <summary>Section 12.2: merge sort.</summary>
public static class Section2
{
    /// <summary>
    /// Merge runs of width 1, then 2, 4, 8... without
    /// recursion.
    /// </summary>
    public static void BottomUpMergeSort<T>(IList<T> items)
        where T : IComparable<T>
    {
        int n = items.Count;
        for (int width = 1; width < n; width *= 2)
        {
            for (int low = 0; low < n; low += 2 * width)
            {
                int mid = Math.Min(low + width, n),
                    high = Math.Min(low + 2 * width, n);
                T[] left = [.. items.Skip(low).Take(mid - low)];
                T[] right =
                [
                    .. items.Skip(mid).Take(high - mid),
                ];
                int i = 0,
                    j = 0;
                for (int k = low; k < high; k++)
                {
                    if (
                        j >= right.Length
                        || (
                            i < left.Length
                            && right[j].CompareTo(left[i]) >= 0
                        )
                    )
                        items[k] = left[i++];
                    else
                        items[k] = right[j++];
                }
            }
        }
    }
    /// <summary>
    /// Split the list into its longest already sorted pieces
    /// (what Timsort looks for).
    /// </summary>
    public static List<List<T>> NaturalRuns<T>(
        IEnumerable<T> items
    )
        where T : IComparable<T>
    {
        var runs = new List<List<T>>();
        foreach (T value in items)
        {
            if (
                runs.Count > 0
                && value.CompareTo(runs[^1][^1]) >= 0
            )
                runs[^1].Add(value);
            else
                runs.Add([value]);
        }
        return runs;
    }
}
