namespace Dsa.Chapter14;

/// <summary>
/// Binary search tree: smaller values to the left, larger to
/// the right.
/// </summary>
public class BinarySearchTree<T>
    where T : IComparable<T>
{
    public BinaryNode<T>? Root { get; private set; }
    public int Size { get; private set; }
    // O(height)
    public void Insert(T value) => Root = Insert(Root, value);

    private BinaryNode<T> Insert(BinaryNode<T>? node, T value)
    {
        if (node is null)
        {
            Size++;
            // found the empty spot
            return new BinaryNode<T>(value);
        }
        int cmp = value.CompareTo(node.Value);
        if (cmp < 0)
            node.Left = Insert(node.Left, value);
        else if (cmp > 0)
            node.Right = Insert(node.Right, value);
        // equal: already there, nothing to do
        return node;
    }
    // O(height)
    public bool Contains(T value)
    {
        var node = Root;
        while (node is not null)
        {
            int cmp = value.CompareTo(node.Value);
            if (cmp == 0)
                return true;
            node = cmp < 0 ? node.Left : node.Right;
        }
        return false;
    }

    public T Minimum()
    {
        var node = Root
            ?? throw new InvalidOperationException(
                "The tree is empty."
            );
        // the smallest is the leftmost
        while (node.Left is not null)
            node = node.Left;
        return node.Value;
    }

    public T Maximum()
    {
        var node = Root
            ?? throw new InvalidOperationException(
                "The tree is empty."
            );
        // the largest is the rightmost
        while (node.Right is not null)
            node = node.Right;
        return node.Value;
    }
    // O(height)
    public void Remove(T value) => Root = Remove(Root, value);

    private BinaryNode<T>? Remove(BinaryNode<T>? node, T value)
    {
        if (node is null)
            throw new KeyNotFoundException($"{value}");
        int cmp = value.CompareTo(node.Value);
        if (cmp < 0)
            node.Left = Remove(node.Left, value);
        else if (cmp > 0)
            node.Right = Remove(node.Right, value);
        // zero or one child: lift the child
        else if (node.Left is null || node.Right is null)
        {
            Size--;
            return node.Left ?? node.Right;
        }
        // two children: take the successor's value
        else
        {
            var successor = node.Right;
            while (successor.Left is not null)
                successor = successor.Left;
            node.Value = successor.Value;
            node.Right = Remove(node.Right, successor.Value);
        }
        return node;
    }

    /// <summary>
    /// The values in order: an in-order traversal of a BST is
    /// sorted.
    /// </summary>
    public List<T> ToList() => BinaryTree.Inorder(Root);
}
