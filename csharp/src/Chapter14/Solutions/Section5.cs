namespace Dsa.Chapter14.Solutions;

/// <summary>Section 14.5: AVL trees.</summary>
public static class Section5
{
    /// <summary>
    /// A BST where, at every node, the two sides differ in
    /// height by at most one.
    /// </summary>
    public static bool IsAvl(BinaryNode<int>? root)
    {
        static bool Balanced(BinaryNode<int>? node) =>
            node is null
            || (
                Math.Abs(
                    BinaryTree.Height(node.Left)
                        - BinaryTree.Height(node.Right)
                ) <= 1
                && Balanced(node.Left)
                && Balanced(node.Right)
            );

        return Section4.IsBst(root) && Balanced(root);
    }
    /// <summary>
    /// Fewest nodes an AVL tree of height h can have: N(h) = 1
    /// + N(h - 1) + N(h - 2).
    /// </summary>
    public static long MinAvlNodes(int h)
    {
        if (h <= 1)
            return Math.Max(h, 0);
        // N(0) and N(1), then climb like Fibonacci
        long before = 0,
            current = 1;
        for (int i = 2; i <= h; i++)
            (before, current) = (current, 1 + current + before);
        return current;
    }
}
