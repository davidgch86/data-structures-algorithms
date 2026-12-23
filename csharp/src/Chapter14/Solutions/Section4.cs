namespace Dsa.Chapter14.Solutions;
/// <summary>
/// Section 14.4: removing from a binary search tree.
/// </summary>
public static class Section4
{
    /// <summary>
    /// Every value must sit strictly between the bounds that
    /// its ancestors impose.
    /// </summary>
    public static bool IsBst(
        BinaryNode<int>? node,
        int? low = null,
        int? high = null
    )
    {
        if (node is null)
            return true;
        if (
            (low is int lo && node.Value <= lo)
            || (high is int hi && node.Value >= hi)
        )
            return false;
        return IsBst(node.Left, low, node.Value)
            && IsBst(node.Right, node.Value, high);
    }
    /// <summary>
    /// Largest value in the BST that is not greater than value,
    /// or null.
    /// </summary>
    public static int? Floor(BinaryNode<int>? node, int value)
    {
        int? best = null;
        while (node is not null)
        {
            if (value < node.Value)
                node = node.Left;
            else
            {
                // a candidate; maybe a closer one is right
                best = node.Value;
                node = node.Right;
            }
        }
        return best;
    }
}
