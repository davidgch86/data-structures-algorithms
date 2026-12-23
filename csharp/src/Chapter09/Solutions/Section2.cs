namespace Dsa.Chapter09.Solutions;

/// <summary>Section 9.2: nodes.</summary>
public static class Section2
{
    /// <summary>
    /// Exercise 9.2.1: build a chain of nodes and return its
    /// first node.
    /// </summary>
    public static Node<T>? BuildChain<T>(IEnumerable<T> items)
    {
        Node<T>? head = null,
            tail = null;
        foreach (var item in items)
        {
            var newNode = new Node<T>(item);
            if (tail is null)
                head = tail = newNode;
            else
            {
                tail.Next = newNode;
                tail = newNode;
            }
        }
        return head;
    }
    /// <summary>
    /// Exercise 9.2.2: count the nodes in a chain.
    /// </summary>
    public static int ChainLength<T>(Node<T>? head)
    {
        var count = 0;
        for (
            var current = head;
            current is not null;
            current = current.Next
        )
            count++;
        return count;
    }
    /// <summary>
    /// Exercise 9.2.3: "a -> b -> c", or "(empty)" for an empty
    /// chain.
    /// </summary>
    public static string ChainToString<T>(Node<T>? head)
    {
        var parts = new List<string>();
        for (
            var current = head;
            current is not null;
            current = current.Next
        )
            parts.Add(current.Data?.ToString() ?? "null");
        return parts.Count > 0
            ? string.Join(" -> ", parts)
            : "(empty)";
    }
}
