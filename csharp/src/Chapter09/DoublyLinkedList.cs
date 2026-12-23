using System.Collections;
using System.Runtime.CompilerServices;

namespace Dsa.Chapter09;

public sealed class DoublyNode<T>(
    T data,
    DoublyNode<T>? prev = null,
    DoublyNode<T>? next = null
)
{
    public T Data { get; set; } = data;
    public DoublyNode<T>? Prev { get; set; } = prev;
    public DoublyNode<T>? Next { get; set; } = next;
}

/// <summary>
/// Doubly linked list: every node knows its previous and next
/// node.
/// </summary>
[CollectionBuilder(
    typeof(DoublyLinkedList),
    nameof(DoublyLinkedList.Create)
)]
public class DoublyLinkedList<T> : IEnumerable<T>
{
    public DoublyNode<T>? Head { get; private set; }
    public DoublyNode<T>? Tail { get; private set; }
    public int Count { get; private set; }

    public DoublyLinkedList() { }

    public DoublyLinkedList(IEnumerable<T> items)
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

    public IEnumerable<T> Backwards()
    {
        for (
            var current = Tail;
            current is not null;
            current = current.Prev
        )
            yield return current.Data;
    }

    public override string ToString() =>
        $"[{string.Join(" <-> ", this)}]";

    public void AddFirst(T item) // O(1)
    {
        var newNode = new DoublyNode<T>(item, null, Head);
        if (Head is null)
            Tail = newNode;
        else
            Head.Prev = newNode;
        Head = newNode;
        Count++;
    }

    public void AddLast(T item) // O(1)
    {
        var newNode = new DoublyNode<T>(item, Tail, null);
        if (Tail is null)
            Head = newNode;
        else
            Tail.Next = newNode;
        Tail = newNode;
        Count++;
    }

    private T Unlink(DoublyNode<T> node) // O(1)
    {
        if (node.Prev is null)
            Head = node.Next;
        else
            node.Prev.Next = node.Next;
        if (node.Next is null)
            Tail = node.Prev;
        else
            node.Next.Prev = node.Prev;
        Count--;
        return node.Data;
    }

    public T RemoveFirst() => // O(1)
        Unlink(
            Head
                ?? throw new InvalidOperationException(
                    "The list is empty."
                )
        );
    // O(1), unlike the singly linked list
    public T RemoveLast() =>
        Unlink(
            Tail
                ?? throw new InvalidOperationException(
                    "The list is empty."
                )
        );
    // O(n) because of the search
    public bool Remove(T item)
    {
        for (
            var current = Head;
            current is not null;
            current = current.Next
        )
        {
            if (
                EqualityComparer<T>.Default.Equals(
                    current.Data,
                    item
                )
            )
            {
                Unlink(current);
                return true;
            }
        }
        return false;
    }
}

public static class DoublyLinkedList
{
    public static DoublyLinkedList<T> Create<T>(
        ReadOnlySpan<T> items
    )
    {
        var list = new DoublyLinkedList<T>();
        foreach (var item in items)
            list.AddLast(item);
        return list;
    }
}
