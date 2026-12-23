namespace Dsa.Chapter10;

/// <summary>The stack ADT.</summary>
public interface IStack<T>
{
    void Push(T item);
    T Pop();
    T Peek();
    bool IsEmpty { get; }
    int Size { get; }
}

/// <summary>
/// Static stack: the top is the last used slot of a fixed
/// array.
/// </summary>
public class ArrayStack<T>(int capacity) : IStack<T>
{
    private readonly T[] items = new T[capacity];
    // number of items = next free slot
    private int top;

    public void Push(T item) // O(1)
    {
        if (top == items.Length)
            throw new InvalidOperationException(
                "The stack is full."
            );
        items[top++] = item;
    }

    public T Pop() // O(1)
    {
        T item = Peek();
        items[--top] = default!;
        return item;
    }

    public T Peek() // O(1)
    {
        if (top == 0)
            throw new InvalidOperationException(
                "The stack is empty."
            );
        return items[top - 1];
    }

    public bool IsEmpty => top == 0;
    public bool IsFull => top == items.Length;
    public int Size => top;
}

/// <summary>
/// Dynamic stack: each node points to the one below it; the top
/// is the head.
/// </summary>
public class LinkedStack<T> : IStack<T>
{
    private sealed record Node(T Value, Node? Below);

    private Node? top;

    public void Push(T item) // O(1)
    {
        top = new Node(item, top);
        Size++;
    }

    public T Pop() // O(1)
    {
        if (top is null)
            throw new InvalidOperationException(
                "The stack is empty."
            );
        T item = top.Value;
        top = top.Below;
        Size--;
        return item;
    }

    public T Peek() =>
        top is null
            ? throw new InvalidOperationException(
                "The stack is empty."
            )
            : top.Value;

    public bool IsEmpty => top is null;
    public int Size { get; private set; }
}
