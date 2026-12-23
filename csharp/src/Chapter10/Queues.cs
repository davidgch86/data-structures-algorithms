namespace Dsa.Chapter10;

/// <summary>
/// Items enter at the tail and leave from the head.
/// </summary>
public class LinkedQueue<T>
{
    private sealed class Node(T value)
    {
        public T Value { get; } = value;
        public Node? Next { get; set; }
    }
    // leaves first
    private Node? head;
    // entered last
    private Node? tail;

    public int Size { get; private set; }
    public bool IsEmpty => Size == 0;

    public void Enqueue(T item) // O(1)
    {
        var node = new Node(item);
        if (tail is null)
            head = node;
        else
            tail.Next = node;
        tail = node;
        Size++;
    }

    public T Dequeue() // O(1)
    {
        if (head is null)
            throw new InvalidOperationException(
                "The queue is empty."
            );
        T item = head.Value;
        head = head.Next;
        // it was the only one
        if (head is null)
            tail = null;
        Size--;
        return item;
    }
}

/// <summary>
/// A fixed array used as a ring: when an index reaches the end,
/// it goes back to 0.
/// </summary>
public class CircularQueue<T>(int capacity)
{
    private readonly T[] items = new T[capacity];
    // index of the first item
    private int front;

    public int Size { get; private set; }
    public bool IsEmpty => Size == 0;
    public bool IsFull => Size == items.Length;

    public void Enqueue(T item) // O(1)
    {
        if (IsFull)
            throw new InvalidOperationException(
                "The queue is full."
            );
        // wrap around
        int back = (front + Size) % items.Length;
        items[back] = item;
        Size++;
    }

    public T Dequeue() // O(1)
    {
        if (Size == 0)
            throw new InvalidOperationException(
                "The queue is empty."
            );
        T item = items[front];
        items[front] = default!;
        // wrap around
        front = (front + 1) % items.Length;
        Size--;
        return item;
    }
}
// larger number: more urgent
public sealed record Job(string Name, int Priority);

/// <summary>
/// Priority queue kept in order: the most urgent job is always
/// at the front.
/// </summary>
public class JobQueue
{
    private readonly LinkedList<Job> jobs = new();
    // O(n): find its place
    public void Enqueue(Job job)
    {
        for (
            var node = jobs.First;
            node is not null;
            node = node.Next
        )
        {
            // strictly greater: ties keep arrival order
            if (job.Priority > node.Value.Priority)
            {
                jobs.AddBefore(node, job);
                return;
            }
        }
        jobs.AddLast(job);
    }

    public Job Dequeue() // O(1)
    {
        if (jobs.First is null)
            throw new InvalidOperationException(
                "The queue is empty."
            );
        Job job = jobs.First.Value;
        jobs.RemoveFirst();
        return job;
    }

    public IEnumerable<string> Names =>
        jobs.Select(job => job.Name);
}
