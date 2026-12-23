using System.Collections;

namespace Dsa.Chapter09;

/// <summary>
/// Circular list that only stores its tail: Tail.Next is the
/// head.
/// </summary>
public class CircularLinkedList<T> : IEnumerable<T>
{
    private Node<T>? tail;
    public int Count { get; private set; }

    public CircularLinkedList() { }

    public CircularLinkedList(IEnumerable<T> items)
    {
        foreach (var item in items)
            AddLast(item);
    }

    public IEnumerator<T> GetEnumerator()
    {
        if (tail is null)
            yield break;
        var current = tail.Next!;
        // count steps: we never reach null
        for (var i = 0; i < Count; i++)
        {
            yield return current.Data;
            current = current.Next!;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public void AddFirst(T item) // O(1)
    {
        var newNode = new Node<T>(item);
        if (tail is null)
        {
            // a single node points to itself
            newNode.Next = newNode;
            tail = newNode;
        }
        else
        {
            newNode.Next = tail.Next;
            tail.Next = newNode;
        }
        Count++;
    }

    public void AddLast(T item) // O(1)
    {
        AddFirst(item);
        // the new node becomes the tail
        tail = tail!.Next;
    }
    // O(1): next one's turn
    public void Rotate()
    {
        if (tail is not null)
            tail = tail.Next;
    }

    public T RemoveAt(int index) // O(n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(
            index,
            Count
        );
        var previous = tail!;
        for (var i = 0; i < index; i++)
            previous = previous.Next!;
        var target = previous.Next!;
        // it was the only node
        if (target == previous)
            tail = null;
        else
        {
            previous.Next = target.Next;
            if (target == tail)
                tail = previous;
        }
        Count--;
        return target.Data;
    }
}
