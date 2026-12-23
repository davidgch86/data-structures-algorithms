namespace Dsa.Chapter14.Solutions;

/// <summary>Section 14.3: binary search trees.</summary>
public static class Section3
{
    /// <summary>
    /// Value of a BST closest to target; in a tie, the smaller
    /// one. Goes down a single branch.
    /// </summary>
    public static int ClosestValue(
        BinaryNode<int>? root,
        int target
    )
    {
        if (root is null)
            throw new ArgumentException("The tree is empty.");
        int best = root.Value;
        for (var node = root; node is not null; )
        {
            // long: the difference of two ints may not fit
            long distance = Math.Abs((long)node.Value - target);
            long record = Math.Abs((long)best - target);
            // ties go to the smaller value
            if (
                distance < record
                || (distance == record && node.Value < best)
            )
                best = node.Value;
            if (node.Value == target)
                break;
            node = target < node.Value ? node.Left : node.Right;
        }
        return best;
    }

    /// <summary>
    /// Value of the parent of value in a BST, found
    /// recursively; null for the root or if absent.
    /// </summary>
    public static T? ParentOf<T>(BinaryNode<T>? node, T value)
        where T : struct, IComparable<T>
    {
        if (node is null)
            return null;
        int cmp = value.CompareTo(node.Value);
        var child = cmp < 0 ? node.Left : node.Right;
        if (child is null || cmp == 0)
            // value is absent, or it is this node
            return null;
        if (value.CompareTo(child.Value) == 0)
            // the child is value: node is the parent
            return node.Value;
        return ParentOf(child, value);
    }
}
