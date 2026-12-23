using Dsa.Chapter11;

namespace Dsa.Chapter12;
/// <summary>
/// Efficient sorting: Shell sort, merge sort, quicksort and
/// heap sort.
/// </summary>
public static class EfficientSorts
{
    /// <summary>
    /// Insertion sort on items that are gap apart, with gaps 1,
    /// 4, 13, 40... from large to small.
    /// </summary>
    public static SortStats ShellSort<T>(IList<T> items)
        where T : IComparable<T>
    {
        var stats = new SortStats();
        int n = items.Count;
        int gap = 1;
        while (gap < n / 3)
            // Knuth's sequence: 1, 4, 13, 40, 121...
            gap = 3 * gap + 1;
        for (; gap >= 1; gap /= 3)
        {
            // insertion sort, but jumping by gap
            for (int i = gap; i < n; i++)
            {
                T value = items[i];
                int j = i;
                while (j >= gap)
                {
                    stats.Comparisons++;
                    if (value.CompareTo(items[j - gap]) >= 0)
                        break;
                    items[j] = items[j - gap];
                    stats.Moves++;
                    j -= gap;
                }
                items[j] = value;
            }
        }
        return stats;
    }
    /// <summary>
    /// Sort each half, then merge the two sorted halves. Always
    /// O(n log n); needs an extra array.
    /// </summary>
    public static SortStats MergeSort<T>(IList<T> items)
        where T : IComparable<T>
    {
        var stats = new SortStats();
        MergeSort(items, 0, items.Count, stats);
        return stats;
    }

    private static void MergeSort<T>(
        IList<T> items,
        int low,
        int high,
        SortStats stats
    )
        where T : IComparable<T>
    {
        // zero or one item: already sorted
        if (high - low < 2)
            return;
        int mid = low + (high - low) / 2;
        MergeSort(items, low, mid, stats);
        MergeSort(items, mid, high, stats);
        T[] left = [.. items.Skip(low).Take(mid - low)];
        T[] right = [.. items.Skip(mid).Take(high - mid)];
        int i = 0,
            j = 0,
            k = low;
        while (i < left.Length && j < right.Length)
        {
            stats.Comparisons++;
            if (right[j].CompareTo(left[i]) < 0)
                items[k++] = right[j++];
            // ties take the left one: stable
            else
                items[k++] = left[i++];
            stats.Moves++;
        }
        // only one of these loops runs
        while (i < left.Length)
        {
            items[k++] = left[i++];
            stats.Moves++;
        }
        while (j < right.Length)
        {
            items[k++] = right[j++];
            stats.Moves++;
        }
    }
    /// <summary>
    /// Put a pivot in its final place, smaller items left and
    /// larger right; repeat on each side.
    /// </summary>
    public static SortStats Quicksort<T>(IList<T> items)
        where T : IComparable<T>
    {
        var stats = new SortStats();
        Quicksort(items, 0, items.Count - 1, stats);
        return stats;
    }

    private static void Quicksort<T>(
        IList<T> items,
        int low,
        int high,
        SortStats stats
    )
        where T : IComparable<T>
    {
        while (low < high)
        {
            int p = Partition(items, low, high, stats);
            // recurse on the smaller side, loop on the larger:
            // the stack never gets deeper than log2(n)
            if (p - low < high - p)
            {
                Quicksort(items, low, p - 1, stats);
                low = p + 1;
            }
            else
            {
                Quicksort(items, p + 1, high, stats);
                high = p - 1;
            }
        }
    }
    /// <summary>
    /// Lomuto partition with the middle item as pivot. Returns
    /// the pivot's final position.
    /// </summary>
    private static int Partition<T>(
        IList<T> items,
        int low,
        int high,
        SortStats stats
    )
        where T : IComparable<T>
    {
        int mid = low + (high - low) / 2;
        // park the pivot at the end
        (items[mid], items[high]) = (items[high], items[mid]);
        T pivot = items[high];
        // items[low..store] are < pivot
        int store = low;
        for (int i = low; i < high; i++)
        {
            stats.Comparisons++;
            if (items[i].CompareTo(pivot) < 0)
            {
                (items[i], items[store]) = (
                    items[store],
                    items[i]
                );
                stats.Moves++;
                store++;
            }
        }
        (items[store], items[high]) = (
            items[high],
            items[store]
        );
        stats.Moves++;
        return store;
    }
    /// <summary>
    /// Turn the list into a max-heap, then move the largest to
    /// the end, one at a time.
    /// </summary>
    public static SortStats HeapSort<T>(IList<T> items)
        where T : IComparable<T>
    {
        var stats = new SortStats();
        int n = items.Count;
        // heapify: fix every parent, bottom up
        for (int i = n / 2 - 1; i >= 0; i--)
            SiftDown(items, i, n, stats);
        for (int end = n - 1; end > 0; end--)
        {
            // the largest goes to its final place
            (items[0], items[end]) = (items[end], items[0]);
            stats.Moves++;
            SiftDown(items, 0, end, stats);
        }
        return stats;
    }
    /// <summary>
    /// Move items[i] down until it is larger than both children
    /// (max-heap).
    /// </summary>
    private static void SiftDown<T>(
        IList<T> items,
        int i,
        int size,
        SortStats stats
    )
        where T : IComparable<T>
    {
        while (true)
        {
            int largest = i;
            foreach (
                int child in new[] { 2 * i + 1, 2 * i + 2 }
            )
            {
                if (child < size)
                {
                    stats.Comparisons++;
                    if (
                        items[largest].CompareTo(items[child])
                        < 0
                    )
                        largest = child;
                }
            }
            if (largest == i)
                return;
            (items[i], items[largest]) = (
                items[largest],
                items[i]
            );
            stats.Moves++;
            i = largest;
        }
    }
}
