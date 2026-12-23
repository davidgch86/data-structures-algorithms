namespace Dsa.Chapter14.Solutions;

/// <summary>Chapter 14 challenges.</summary>
public static class Challenges
{
    /// <summary>
    /// In a BST, the first node where a and b go to different
    /// sides (or one of them is found).
    /// </summary>
    public static T? LowestCommonAncestor<T>(
        BinaryNode<T>? node,
        T a,
        T b
    )
        where T : struct, IComparable<T>
    {
        while (node is not null)
        {
            if (
                a.CompareTo(node.Value) < 0
                && b.CompareTo(node.Value) < 0
            )
                node = node.Left;
            else if (
                a.CompareTo(node.Value) > 0
                && b.CompareTo(node.Value) > 0
            )
                node = node.Right;
            else
                return node.Value;
        }
        return null;
    }
    /// <summary>
    /// The middle value becomes the root; each half becomes a
    /// subtree. Height is about log n.
    /// </summary>
    public static BinaryNode<T>? BalancedFromSorted<T>(
        IList<T> values
    ) => Build(values, 0, values.Count);

    private static BinaryNode<T>? Build<T>(
        IList<T> values,
        int low,
        int high
    )
    {
        if (low >= high)
            return null;
        int mid = low + (high - low) / 2;
        return new BinaryNode<T>(
            values[mid],
            Build(values, low, mid),
            Build(values, mid + 1, high)
        );
    }
    /// <summary>
    /// Swap the left and right children of every node.
    /// </summary>
    public static void Mirror<T>(BinaryNode<T>? node)
    {
        if (node is null)
            return;
        (node.Left, node.Right) = (node.Right, node.Left);
        Mirror(node.Left);
        Mirror(node.Right);
    }
}
