namespace Dsa.Chapter12.Solutions;

/// <summary>Section 12.3: quicksort.</summary>
public static class Section3
{
    /// <summary>
    /// Dutch national flag: [..lt] &lt; pivot, [lt..gt] ==
    /// pivot, [gt..] &gt; pivot.
    /// </summary>
    public static (int Lt, int Gt) ThreeWayPartition<T>(
        IList<T> items,
        T pivot,
        int low = 0,
        int high = -1
    )
        where T : IComparable<T>
    {
        int lt = low,
            i = low,
            gt = high < 0 ? items.Count : high;
        while (i < gt)
        {
            int cmp = items[i].CompareTo(pivot);
            if (cmp < 0)
            {
                (items[lt], items[i]) = (items[i], items[lt]);
                lt++;
                i++;
            }
            else if (cmp > 0)
            {
                gt--;
                (items[gt], items[i]) = (items[i], items[gt]);
            }
            else
                i++;
        }
        return (lt, gt);
    }
    /// <summary>
    /// Quicksort that groups all copies of the pivot at once:
    /// fast with many repeated values.
    /// </summary>
    public static void ThreeWayQuicksort<T>(IList<T> items)
        where T : IComparable<T> => Sort(items, 0, items.Count);

    private static void Sort<T>(
        IList<T> items,
        int low,
        int high
    )
        where T : IComparable<T>
    {
        if (high - low < 2)
            return;
        var (lt, gt) = ThreeWayPartition(
            items,
            items[low + (high - low) / 2],
            low,
            high
        );
        Sort(items, low, lt);
        Sort(items, gt, high);
    }
}
