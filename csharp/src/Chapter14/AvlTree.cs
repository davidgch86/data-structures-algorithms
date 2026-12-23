namespace Dsa.Chapter14;

public sealed class AvlNode<T>(T value)
{
    public T Value { get; } = value;
    public AvlNode<T>? Left { get; set; }
    public AvlNode<T>? Right { get; set; }
    public int Height { get; set; } = 1;
}

/// <summary>
/// AVL tree: a binary search tree that rotates to keep both
/// sides of every node balanced.
/// </summary>
public class AvlTree<T>
    where T : IComparable<T>
{
    public AvlNode<T>? Root { get; private set; }
    // a log, to follow what happened
    public List<string> Rotations { get; } = [];
    public int Height => HeightOf(Root);

    private static int HeightOf(AvlNode<T>? node) =>
        node?.Height ?? 0;

    private static void Update(AvlNode<T> node) =>
        node.Height =
            1
            + Math.Max(
                HeightOf(node.Left),
                HeightOf(node.Right)
            );

    /// <summary>
    /// Height of the left side minus height of the right side;
    /// AVL keeps it in -1, 0 or 1.
    /// </summary>
    public static int BalanceFactor(AvlNode<T> node) =>
        HeightOf(node.Left) - HeightOf(node.Right);

    /// <summary>
    /// The left child goes up; the old top becomes its right
    /// child.
    /// </summary>
    private static AvlNode<T> RotateRight(AvlNode<T> top)
    {
        var child = top.Left!;
        // the middle subtree changes parent
        top.Left = child.Right;
        child.Right = top;
        Update(top);
        Update(child);
        return child;
    }

    /// <summary>
    /// The right child goes up; the old top becomes its left
    /// child.
    /// </summary>
    private static AvlNode<T> RotateLeft(AvlNode<T> top)
    {
        var child = top.Right!;
        top.Right = child.Left;
        child.Left = top;
        Update(top);
        Update(child);
        return child;
    }
    // O(log n), always
    public void Insert(T value) => Root = Insert(Root, value);

    private AvlNode<T> Insert(AvlNode<T>? node, T value)
    {
        if (node is null)
            return new AvlNode<T>(value);
        int cmp = value.CompareTo(node.Value);
        if (cmp < 0)
            node.Left = Insert(node.Left, value);
        else if (cmp > 0)
            node.Right = Insert(node.Right, value);
        else
            return node;
        Update(node);
        return Rebalance(node);
    }

    private AvlNode<T> Rebalance(AvlNode<T> node)
    {
        int balance = BalanceFactor(node);
        // too tall on the left
        if (balance > 1)
        {
            // left-right case: first fix the child
            if (BalanceFactor(node.Left!) < 0)
            {
                node.Left = RotateLeft(node.Left!);
                Rotations.Add($"double right at {node.Value}");
            }
            else
                Rotations.Add($"right at {node.Value}");
            return RotateRight(node);
        }
        // too tall on the right
        if (balance < -1)
        {
            // right-left case
            if (BalanceFactor(node.Right!) > 0)
            {
                node.Right = RotateRight(node.Right!);
                Rotations.Add($"double left at {node.Value}");
            }
            else
                Rotations.Add($"left at {node.Value}");
            return RotateLeft(node);
        }
        return node;
    }

    public List<T> Preorder()
    {
        var result = new List<T>();
        var pending = new Stack<AvlNode<T>>();
        if (Root is not null)
            pending.Push(Root);
        // an explicit stack instead of recursion
        while (pending.Count > 0)
        {
            var node = pending.Pop();
            result.Add(node.Value);
            // right first, so left comes out first
            if (node.Right is not null)
                pending.Push(node.Right);
            if (node.Left is not null)
                pending.Push(node.Left);
        }
        return result;
    }
}
