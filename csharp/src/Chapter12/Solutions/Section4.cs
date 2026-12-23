namespace Dsa.Chapter12.Solutions;
/// <summary>
/// Section 12.4: the heap and the priority queue.
/// </summary>
public static class Section4
{
    /// <summary>
    /// Keep a min-heap with the k largest seen so far: O(n log
    /// k). Largest first.
    /// </summary>
    public static List<T> KLargest<T>(
        IEnumerable<T> items,
        int k
    )
        where T : IComparable<T>
    {
        if (k <= 0)
            return [];
        var heap = new BinaryHeap<T>();
        foreach (T value in items)
        {
            heap.Push(value);
            if (heap.Size > k)
                // drop the smallest of the k + 1
                heap.Pop();
        }
        var result = new List<T>();
        while (!heap.IsEmpty)
            result.Add(heap.Pop());
        result.Reverse();
        return result;
    }
    /// <summary>
    /// Merge k sorted lists with a heap of (value, list index,
    /// position).
    /// </summary>
    public static List<int> MergeKSorted(IList<int[]> lists)
    {
        var heap =
            new BinaryHeap<(int Value, int List, int Pos)>();
        for (int i = 0; i < lists.Count; i++)
        {
            if (lists[i].Length > 0)
                heap.Push((lists[i][0], i, 0));
        }
        var result = new List<int>();
        while (!heap.IsEmpty)
        {
            var (value, i, pos) = heap.Pop();
            result.Add(value);
            if (pos + 1 < lists[i].Length)
                heap.Push((lists[i][pos + 1], i, pos + 1));
        }
        return result;
    }
}
