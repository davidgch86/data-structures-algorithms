using System.Collections;

namespace Dsa.Chapter09.Solutions;
/// <summary>
/// Exercise 9.4.1: browser history with back and forward.
/// </summary>
public class BrowserHistory(string home)
{
    private DoublyNode<string> current = new(home);

    public string Current => current.Data;

    public void Visit(string url)
    {
        var newPage = new DoublyNode<string>(
            url,
            current,
            null
        );
        // visiting drops the "forward" pages
        current.Next = newPage;
        current = newPage;
    }

    public string Back()
    {
        if (current.Prev is not null)
            current = current.Prev;
        return current.Data;
    }

    public string Forward()
    {
        if (current.Next is not null)
            current = current.Next;
        return current.Data;
    }
}
/// <summary>
/// Exercise 9.4.2: doubly linked list with a sentinel node. No
/// edge cases.
/// </summary>
public class SentinelDoublyLinkedList<T> : IEnumerable<T>
{
    private readonly DoublyNode<T?> sentinel = new(default);
    public int Count { get; private set; }

    public SentinelDoublyLinkedList()
    {
        sentinel.Prev = sentinel.Next = sentinel;
    }

    public SentinelDoublyLinkedList(IEnumerable<T> items)
        : this()
    {
        foreach (var item in items)
            AddLast(item);
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (
            var current = sentinel.Next!;
            current != sentinel;
            current = current.Next!
        )
            yield return current.Data!;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private void InsertAfter(DoublyNode<T?> node, T item)
    {
        var newNode = new DoublyNode<T?>(item, node, node.Next);
        node.Next!.Prev = newNode;
        node.Next = newNode;
        Count++;
    }

    private T Unlink(DoublyNode<T?> node)
    {
        // no ifs: every node has neighbors
        node.Prev!.Next = node.Next;
        node.Next!.Prev = node.Prev;
        Count--;
        return node.Data!;
    }

    public void AddFirst(T item) => InsertAfter(sentinel, item);

    public void AddLast(T item) =>
        InsertAfter(sentinel.Prev!, item);

    public T RemoveFirst() =>
        Count == 0
            ? throw new InvalidOperationException(
                "The list is empty."
            )
            : Unlink(sentinel.Next!);

    public T RemoveLast() =>
        Count == 0
            ? throw new InvalidOperationException(
                "The list is empty."
            )
            : Unlink(sentinel.Prev!);
}

public static class Section4
{
    /// <summary>
    /// Exercise 9.4.3: walk from both ends toward the middle.
    /// </summary>
    public static bool IsPalindrome<T>(
        DoublyLinkedList<T> items
    )
    {
        DoublyNode<T>? left = items.Head,
            right = items.Tail;
        for (var i = 0; i < items.Count / 2; i++)
        {
            if (
                !EqualityComparer<T>.Default.Equals(
                    left!.Data,
                    right!.Data
                )
            )
                return false;
            left = left.Next;
            right = right.Prev;
        }
        return true;
    }
}
