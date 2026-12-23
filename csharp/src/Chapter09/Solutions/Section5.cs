using System.Collections;

namespace Dsa.Chapter09.Solutions;

public static class Section5
{
    /// <summary>
    /// Exercise 9.5.1: order in which people leave the Josephus
    /// circle.
    /// </summary>
    public static List<int> EliminationOrder(int n, int k)
    {
        var circle = new CircularLinkedList<int>(
            Enumerable.Range(1, n)
        );
        var order = new List<int>();
        while (circle.Count > 0)
        {
            for (var i = 0; i < k - 1; i++)
                circle.Rotate();
            order.Add(circle.RemoveAt(0));
        }
        return order;
    }
    /// <summary>
    /// Exercise 9.5.2: order in which tasks finish when each
    /// gets `quantum` units per turn.
    /// </summary>
    public static List<string> RoundRobin(
        IEnumerable<(string Name, int Duration)> tasks,
        int quantum
    )
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(quantum, 1);
        var queue = new CircularLinkedList<(
            string Name,
            int Remaining
        )>(tasks);
        var finished = new List<string>();
        while (queue.Count > 0)
        {
            var (name, remaining) = queue.RemoveAt(0);
            remaining -= quantum;
            if (remaining <= 0)
                finished.Add(name);
            // back to the end of the circle
            else
                queue.AddLast((name, remaining));
        }
        return finished;
    }
}
/// <summary>
/// Exercise 9.5.3: circular doubly linked list.
/// </summary>
public class CircularDoublyLinkedList<T> : IEnumerable<T>
{
    public DoublyNode<T>? Head { get; private set; }
    public int Count { get; private set; }

    public CircularDoublyLinkedList() { }

    public CircularDoublyLinkedList(IEnumerable<T> items)
    {
        foreach (var item in items)
            InsertLast(item);
    }

    public IEnumerator<T> GetEnumerator()
    {
        var current = Head;
        for (var i = 0; i < Count; i++)
        {
            yield return current!.Data;
            current = current.Next;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IEnumerable<T> Backwards()
    {
        var current = Head?.Prev;
        for (var i = 0; i < Count; i++)
        {
            yield return current!.Data;
            current = current.Prev;
        }
    }

    public void InsertFirst(T item)
    {
        InsertLast(item);
        // the new last node becomes the head
        Head = Head!.Prev;
    }

    public void InsertLast(T item)
    {
        var newNode = new DoublyNode<T>(item);
        if (Head is null)
        {
            newNode.Prev = newNode.Next = newNode;
            Head = newNode;
        }
        else
        {
            var last = Head.Prev!;
            newNode.Prev = last;
            newNode.Next = Head;
            last.Next = newNode;
            Head.Prev = newNode;
        }
        Count++;
    }

    public T RemoveAt(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(
            index,
            Count
        );
        var target = Head!;
        for (var i = 0; i < index; i++)
            target = target.Next!;
        if (Count == 1)
            Head = null;
        else
        {
            target.Prev!.Next = target.Next;
            target.Next!.Prev = target.Prev;
            if (target == Head)
                Head = target.Next;
        }
        Count--;
        return target.Data;
    }

    public override string ToString() =>
        string.Join(" <-> ", this) + " <-> (back to start)";
}
