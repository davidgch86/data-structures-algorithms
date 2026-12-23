namespace Dsa.Chapter10.Solutions;
/// <summary>
/// A queue built from two stacks: O(1) amortized per operation.
/// </summary>
public class QueueWithTwoStacks<T>
{
    private readonly LinkedStack<T> inbox = new();
    private readonly LinkedStack<T> outbox = new();

    public void Enqueue(T item) => inbox.Push(item);

    public T Dequeue()
    {
        if (outbox.IsEmpty)
        {
            // pour: the oldest ends on top
            while (!inbox.IsEmpty)
                outbox.Push(inbox.Pop());
        }
        return outbox.Pop();
    }

    public int Size => inbox.Size + outbox.Size;
}
/// <summary>
/// A stack of numbers that also answers Min() in O(1).
/// </summary>
public class MinStack
{
    private readonly LinkedStack<int> items = new();
    // the minimum at each height
    private readonly LinkedStack<int> mins = new();

    public void Push(int item)
    {
        items.Push(item);
        mins.Push(
            mins.IsEmpty ? item : Math.Min(item, mins.Peek())
        );
    }

    public int Pop()
    {
        mins.Pop();
        return items.Pop();
    }

    public int Min() => mins.Peek();
}

public static class Challenges
{
    /// <summary>
    /// A new stack with the items upside down; the original is
    /// left as it was.
    /// </summary>
    public static LinkedStack<T> MirrorStack<T>(
        LinkedStack<T> stack
    )
    {
        var temporary = new LinkedStack<T>();
        var mirror = new LinkedStack<T>();
        while (!stack.IsEmpty)
        {
            T item = stack.Pop();
            temporary.Push(item);
            // the original bottom ends on top
            mirror.Push(item);
        }
        while (!temporary.IsEmpty)
            // rebuild the original
            stack.Push(temporary.Pop());
        return mirror;
    }
}
