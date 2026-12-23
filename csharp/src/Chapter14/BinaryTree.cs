namespace Dsa.Chapter14;

public sealed class BinaryNode<T>(
    T value,
    BinaryNode<T>? left = null,
    BinaryNode<T>? right = null
)
{
    public T Value { get; set; } = value;
    public BinaryNode<T>? Left { get; set; } = left;
    public BinaryNode<T>? Right { get; set; } = right;
}
/// <summary>
/// The four classic traversals of a binary tree.
/// </summary>
public static class BinaryTree
{
    /// <summary>
    /// Root, then left subtree, then right subtree.
    /// </summary>
    public static List<T> Preorder<T>(BinaryNode<T>? node)
    {
        var result = new List<T>();
        Visit(node);
        return result;

        void Visit(BinaryNode<T>? node)
        {
            if (node is null)
                return;
            result.Add(node.Value);
            Visit(node.Left);
            Visit(node.Right);
        }
    }
    /// <summary>
    /// Left subtree, then root, then right subtree.
    /// </summary>
    public static List<T> Inorder<T>(BinaryNode<T>? node)
    {
        var result = new List<T>();
        Visit(node);
        return result;

        void Visit(BinaryNode<T>? node)
        {
            if (node is null)
                return;
            Visit(node.Left);
            result.Add(node.Value);
            Visit(node.Right);
        }
    }
    /// <summary>
    /// Left subtree, then right subtree, then root.
    /// </summary>
    public static List<T> Postorder<T>(BinaryNode<T>? node)
    {
        var result = new List<T>();
        Visit(node);
        return result;

        void Visit(BinaryNode<T>? node)
        {
            if (node is null)
                return;
            Visit(node.Left);
            Visit(node.Right);
            result.Add(node.Value);
        }
    }
    /// <summary>
    /// Level by level, left to right, with a queue (breadth-
    /// first, as in chapter 10).
    /// </summary>
    public static List<T> LevelOrder<T>(BinaryNode<T>? root)
    {
        var result = new List<T>();
        var pending = new Queue<BinaryNode<T>>();
        if (root is not null)
            pending.Enqueue(root);
        while (pending.Count > 0)
        {
            var node = pending.Dequeue();
            result.Add(node.Value);
            if (node.Left is not null)
                pending.Enqueue(node.Left);
            if (node.Right is not null)
                pending.Enqueue(node.Right);
        }
        return result;
    }
    /// <summary>
    /// Number of levels: 0 for an empty tree.
    /// </summary>
    public static int Height<T>(BinaryNode<T>? node) =>
        node is null
            ? 0
            : 1
                + Math.Max(
                    Height(node.Left),
                    Height(node.Right)
                );
}
