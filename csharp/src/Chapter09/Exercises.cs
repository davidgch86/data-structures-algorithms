namespace Dsa.Chapter09;

/// <summary>
/// Worked exercises from chapter 9: operations written outside
/// the list class.
/// </summary>
public static class Exercises
{
    public static bool AreEqual<T>(
        SinglyLinkedList<T> a,
        SinglyLinkedList<T> b
    )
    {
        Node<T>? x = a.Head,
            y = b.Head;
        while (x is not null && y is not null)
        {
            if (
                !EqualityComparer<T>.Default.Equals(
                    x.Data,
                    y.Data
                )
            )
                return false;
            x = x.Next;
            y = y.Next;
        }
        // both must end at the same time
        return x is null && y is null;
    }

    public static SinglyLinkedList<T> RemoveDuplicates<T>(
        SinglyLinkedList<T> items
    )
    {
        var seen = new HashSet<T>();
        var result = new SinglyLinkedList<T>();
        foreach (var item in items)
            // Add returns false if it was already there
            if (seen.Add(item))
                result.AddLast(item);
        return result;
    }

    public static int RecursiveSum(Node<int>? node) =>
        node is null ? 0 : node.Data + RecursiveSum(node.Next);

    public static SinglyLinkedList<int> MergeSorted(
        SinglyLinkedList<int> a,
        SinglyLinkedList<int> b
    )
    {
        var result = new SinglyLinkedList<int>();
        Node<int>? x = a.Head,
            y = b.Head;
        while (x is not null && y is not null)
        {
            if (x.Data <= y.Data)
            {
                result.AddLast(x.Data);
                x = x.Next;
            }
            else
            {
                result.AddLast(y.Data);
                y = y.Next;
            }
        }
        for (
            var rest = x ?? y;
            rest is not null;
            rest = rest.Next
        )
            result.AddLast(rest.Data);
        return result;
    }

    public static int Josephus(int n, int k)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(k, 1);
        var circle = new CircularLinkedList<int>(
            Enumerable.Range(1, n)
        );
        while (circle.Count > 1)
        {
            for (var i = 0; i < k - 1; i++)
                circle.Rotate();
            circle.RemoveAt(0);
        }
        return circle.First();
    }
}
