namespace Dsa.Chapter12.Solutions;

/// <summary>Section 12.5: heap sort.</summary>
public static class Section5
{
    /// <summary>
    /// True if no child is larger than its parent.
    /// </summary>
    public static bool IsMaxHeap<T>(IList<T> items)
        where T : IComparable<T> =>
        Enumerable
            .Range(1, Math.Max(0, items.Count - 1))
            .All(i =>
                items[(i - 1) / 2].CompareTo(items[i]) >= 0
            );
    /// <summary>
    /// The simple version: push everything into a min-heap and
    /// pop it all. Uses O(n) extra space.
    /// </summary>
    public static List<T> HeapSortWithHeap<T>(
        IEnumerable<T> items
    )
        where T : IComparable<T>
    {
        var heap = new BinaryHeap<T>();
        foreach (T value in items)
            heap.Push(value);
        var result = new List<T>();
        while (!heap.IsEmpty)
            result.Add(heap.Pop());
        return result;
    }
}
