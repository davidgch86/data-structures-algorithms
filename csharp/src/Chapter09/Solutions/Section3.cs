namespace Dsa.Chapter09.Solutions;

/// <summary>Section 9.3: singly linked list.</summary>
public static class Section3
{
    /// <summary>
    /// Exercise 9.3.1: reverse the list in place in O(n)
    /// without creating nodes.
    /// </summary>
    public static void Reverse<T>(SinglyLinkedList<T> items)
    {
        Node<T>? previous = null,
            current = items.Head;
        items.Tail = items.Head;
        while (current is not null)
        {
            var following = current.Next;
            // turn the arrow around
            current.Next = previous;
            previous = current;
            current = following;
        }
        items.Head = previous;
    }
    /// <summary>
    /// Exercise 9.3.2: new list with the items from start
    /// (inclusive) to end (exclusive).
    /// </summary>
    public static SinglyLinkedList<T> Sublist<T>(
        SinglyLinkedList<T> items,
        int start,
        int end
    )
    {
        if (start < 0 || start > end || end > items.Count)
            throw new ArgumentOutOfRangeException(
                nameof(end),
                "Invalid range."
            );
        var result = new SinglyLinkedList<T>();
        foreach (
            var item in items.Skip(start).Take(end - start)
        )
            result.AddLast(item);
        return result;
    }
    /// <summary>
    /// Exercise 9.3.3: remove every occurrence of item and
    /// return how many were removed.
    /// </summary>
    public static int RemoveAll<T>(
        SinglyLinkedList<T> items,
        T item
    )
    {
        var removed = 0;
        while (items.Remove(item))
            removed++;
        return removed;
    }
    /// <summary>
    /// Exercise 9.3.4: middle item in one pass (slow and fast
    /// pointers).
    /// With an even count it returns the second of the two
    /// middle items.
    /// </summary>
    public static T Middle<T>(SinglyLinkedList<T> items)
    {
        var slow = items.Head
            ?? throw new InvalidOperationException(
                "The list is empty."
            );
        var fast = items.Head;
        while (fast?.Next is not null)
        {
            slow = slow.Next!;
            fast = fast.Next.Next;
        }
        return slow.Data;
    }
}
