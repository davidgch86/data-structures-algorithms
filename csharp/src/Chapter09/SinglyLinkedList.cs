using System.Collections;
using System.Runtime.CompilerServices;

namespace Dsa.Chapter09;

/// <summary>
/// Singly linked list that keeps references to its head and
/// tail.
/// </summary>
[CollectionBuilder(
    typeof(SinglyLinkedList),
    nameof(SinglyLinkedList.Create)
)]
public class SinglyLinkedList<T> : IEnumerable<T>
{
    public Node<T>? Head { get; internal set; }
    public Node<T>? Tail { get; internal set; }
    public int Count { get; private set; }
    public bool IsEmpty => Count == 0;

    public SinglyLinkedList() { }

    public SinglyLinkedList(IEnumerable<T> items)
    {
        foreach (var item in items)
            AddLast(item);
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (
            var current = Head;
            current is not null;
            current = current.Next
        )
            yield return current.Data;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    // O(n): this is not an array!
    public T this[int index] => NodeAt(index).Data;

    public override string ToString() =>
        $"[{string.Join(" -> ", this)}]";

    public void AddFirst(T item) // O(1)
    {
        Head = new Node<T>(item, Head);
        // if it was empty, it is also the tail
        Tail ??= Head;
        Count++;
    }
    // O(1) thanks to the tail
    public void AddLast(T item)
    {
        var newNode = new Node<T>(item);
        if (Tail is null)
            Head = Tail = newNode;
        else
        {
            Tail.Next = newNode;
            Tail = newNode;
        }
        Count++;
    }

    public void Insert(int index, T item) // O(n)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(
            index,
            Count
        );
        if (index == 0)
            AddFirst(item);
        else if (index == Count)
            AddLast(item);
        else
        {
            var previous = NodeAt(index - 1);
            previous.Next = new Node<T>(item, previous.Next);
            Count++;
        }
    }

    public T RemoveFirst() // O(1)
    {
        var head = Head
            ?? throw new InvalidOperationException(
                "The list is empty."
            );
        Head = head.Next;
        if (Head is null)
            Tail = null;
        Count--;
        return head.Data;
    }
    // O(n): we must find the second-to-last node
    public T RemoveLast()
    {
        var tail = Tail
            ?? throw new InvalidOperationException(
                "The list is empty."
            );
        if (Head == tail)
            return RemoveFirst();
        var previous = Head!;
        while (previous.Next != tail)
            previous = previous.Next!;
        previous.Next = null;
        Tail = previous;
        Count--;
        return tail.Data;
    }

    /// <summary>
    /// Removes the first occurrence of item. Returns true if it
    /// was found.
    /// </summary>
    public bool Remove(T item) // O(n)
    {
        Node<T>? previous = null,
            current = Head;
        while (
            current is not null
            && !EqualityComparer<T>.Default.Equals(
                current.Data,
                item
            )
        )
        {
            previous = current;
            current = current.Next;
        }
        // not found
        if (current is null)
            return false;
        // it was the head
        if (previous is null)
        {
            RemoveFirst();
            return true;
        }
        // skip over it
        previous.Next = current.Next;
        // don't forget the tail!
        if (current == Tail)
            Tail = previous;
        Count--;
        return true;
    }

    public int IndexOf(T item) // O(n)
    {
        var index = 0;
        foreach (var current in this)
        {
            if (
                EqualityComparer<T>.Default.Equals(
                    current,
                    item
                )
            )
                return index;
            index++;
        }
        // not found
        return -1;
    }

    public bool Contains(T item) => IndexOf(item) != -1;

    private Node<T> NodeAt(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(
            index,
            Count
        );
        var current = Head!;
        for (var i = 0; i < index; i++)
            current = current.Next!;
        return current;
    }
}

/// <summary>
/// Enables <c>SinglyLinkedList&lt;int&gt; list = [1, 2, 3];</c>
/// </summary>
public static class SinglyLinkedList
{
    public static SinglyLinkedList<T> Create<T>(
        ReadOnlySpan<T> items
    )
    {
        var list = new SinglyLinkedList<T>();
        foreach (var item in items)
            list.AddLast(item);
        return list;
    }
}
