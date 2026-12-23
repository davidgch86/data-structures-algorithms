namespace Dsa.Chapter12;

/// <summary>
/// Min-heap in a list: the children of i are 2i + 1 and 2i + 2;
/// its parent is (i - 1) / 2.
/// </summary>
public class BinaryHeap<T>
    where T : IComparable<T>
{
    private readonly List<T> items = [];

    public int Size => items.Count;
    public bool IsEmpty => items.Count == 0;
    // O(log n)
    public void Push(T item)
    {
        items.Add(item);
        int i = items.Count - 1;
        // sift up: swap with the parent while smaller
        while (i > 0)
        {
            int parent = (i - 1) / 2;
            if (items[i].CompareTo(items[parent]) >= 0)
                break;
            (items[i], items[parent]) = (
                items[parent],
                items[i]
            );
            i = parent;
        }
    }
    // O(log n)
    public T Pop()
    {
        if (items.Count == 0)
            throw new InvalidOperationException(
                "The heap is empty."
            );
        T smallest = items[0];
        T last = items[^1];
        items.RemoveAt(items.Count - 1);
        if (items.Count > 0)
        {
            // the last leaf takes the root's place...
            items[0] = last;
            // ...and sinks to where it belongs
            SiftDown(0);
        }
        return smallest;
    }

    public T Peek() => // O(1)
        items.Count > 0
            ? items[0]
            : throw new InvalidOperationException(
                "The heap is empty."
            );

    private void SiftDown(int i)
    {
        while (true)
        {
            int smallest = i;
            foreach (
                int child in new[] { 2 * i + 1, 2 * i + 2 }
            )
            {
                if (
                    child < items.Count
                    && items[child].CompareTo(items[smallest])
                        < 0
                )
                    smallest = child;
            }
            if (smallest == i)
                return;
            (items[i], items[smallest]) = (
                items[smallest],
                items[i]
            );
            i = smallest;
        }
    }
}

/// <summary>
/// The job queue of chapter 10, now with O(log n) enqueue and
/// dequeue.
/// </summary>
public class HeapJobQueue
{
    private sealed record Entry(
        int Priority,
        int Arrival,
        string Name
    ) : IComparable<Entry>
    {
        // larger priority first, then arrival order
        public int CompareTo(Entry? other) =>
            other!.Priority != Priority
                ? other.Priority.CompareTo(Priority)
                : Arrival.CompareTo(other.Arrival);
    }

    private readonly BinaryHeap<Entry> heap = new();
    private int arrivals;

    public void Enqueue(string name, int priority) =>
        heap.Push(new Entry(priority, arrivals++, name));

    public string Dequeue() => heap.Pop().Name;

    public bool IsEmpty => heap.IsEmpty;
}
