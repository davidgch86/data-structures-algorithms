using Dsa.Chapter11;

namespace Dsa.Chapter12.Solutions;
/// <summary>
/// Median of a stream of numbers: a max-heap for the lower
/// half, a min-heap for the upper.
/// </summary>
public class RunningMedian
{
    // stores negated values: a max-heap
    private readonly BinaryHeap<double> low = new();
    private readonly BinaryHeap<double> high = new();

    public void Add(double value)
    {
        if (low.IsEmpty || value <= -low.Peek())
            low.Push(-value);
        else
            high.Push(value);
        // rebalance: sizes differ by at most 1
        if (low.Size > high.Size + 1)
            high.Push(-low.Pop());
        else if (high.Size > low.Size)
            low.Push(-high.Pop());
    }

    public double Median()
    {
        if (low.IsEmpty)
            throw new InvalidOperationException(
                "No values yet."
            );
        return low.Size > high.Size
            ? -low.Peek()
            : (-low.Peek() + high.Peek()) / 2;
    }
}

/// <summary>Chapter 12 challenges.</summary>
public static class Challenges
{
    /// <summary>
    /// Every item is at most k places from its final spot: a
    /// heap of k + 1 sorts it, O(n log k).
    /// </summary>
    public static List<int> SortNearlySorted(
        IEnumerable<int> items,
        int k
    )
    {
        var heap = new BinaryHeap<int>();
        var result = new List<int>();
        foreach (int value in items)
        {
            heap.Push(value);
            if (heap.Size > k)
                result.Add(heap.Pop());
        }
        while (!heap.IsEmpty)
            result.Add(heap.Pop());
        return result;
    }
    /// <summary>
    /// Quicksort for large pieces, insertion sort once a piece
    /// is smaller than cutoff.
    /// </summary>
    public static void HybridQuicksort<T>(
        List<T> items,
        int cutoff = 16
    )
        where T : IComparable<T>
    {
        // fewer than cutoff items, and never fewer than 2
        if (items.Count < Math.Max(cutoff, 2))
        {
            ElementarySorts.InsertionSort(items);
            return;
        }
        T pivot = items[items.Count / 2];
        List<T> smaller =
        [
            .. items.Where(v => v.CompareTo(pivot) < 0),
        ];
        List<T> equal =
        [
            .. items.Where(v => v.CompareTo(pivot) == 0),
        ];
        List<T> larger =
        [
            .. items.Where(v => v.CompareTo(pivot) > 0),
        ];
        HybridQuicksort(smaller, cutoff);
        HybridQuicksort(larger, cutoff);
        items.Clear();
        items.AddRange([.. smaller, .. equal, .. larger]);
    }
}
