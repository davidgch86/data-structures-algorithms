namespace Dsa.Chapter13;

/// <summary>Sequential and binary search.</summary>
public static class Searching
{
    /// <summary>
    /// Look at every item until target appears. O(n). Returns
    /// its index or -1.
    /// </summary>
    public static int LinearSearch<T>(IList<T> items, T target)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (
                EqualityComparer<T>.Default.Equals(
                    items[i],
                    target
                )
            )
                return i;
        }
        return -1;
    }
    /// <summary>
    /// Halve the search range of a SORTED list on every step.
    /// O(log n). Returns an index or -1.
    /// </summary>
    public static int BinarySearch<T>(IList<T> items, T target)
        where T : IComparable<T>
    {
        int low = 0,
            high = items.Count - 1;
        while (low <= high)
        {
            // same as (low + high) / 2, without overflow
            int mid = low + (high - low) / 2;
            int cmp = items[mid].CompareTo(target);
            if (cmp < 0)
                // target can only be to the right
                low = mid + 1;
            else if (cmp > 0)
                // target can only be to the left
                high = mid - 1;
            else
                return mid;
        }
        return -1;
    }
    /// <summary>
    /// First position whose value is not smaller than target
    /// (where target would be inserted).
    /// </summary>
    public static int LowerBound<T>(IList<T> items, T target)
        where T : IComparable<T>
    {
        // the answer is in [low, high]
        int low = 0,
            high = items.Count;
        while (low < high)
        {
            int mid = low + (high - low) / 2;
            if (items[mid].CompareTo(target) < 0)
                low = mid + 1;
            else
                high = mid;
        }
        return low;
    }
}
