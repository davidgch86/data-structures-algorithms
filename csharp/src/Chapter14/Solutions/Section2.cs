namespace Dsa.Chapter14.Solutions;
/// <summary>
/// Section 14.2: binary trees and traversals.
/// </summary>
public static class Section2
{
    /// <summary>
    /// Pre-order without recursion: our own stack does the job
    /// of the call stack.
    /// </summary>
    public static List<T> PreorderIterative<T>(
        BinaryNode<T>? root
    )
    {
        var result = new List<T>();
        var pending = new Stack<BinaryNode<T>>();
        if (root is not null)
            pending.Push(root);
        while (pending.Count > 0)
        {
            var node = pending.Pop();
            result.Add(node.Value);
            // pushed first, so it comes out last
            if (node.Right is not null)
                pending.Push(node.Right);
            if (node.Left is not null)
                pending.Push(node.Left);
        }
        return result;
    }
    /// <summary>
    /// Count the levels by walking the tree one whole level at
    /// a time.
    /// </summary>
    public static int HeightIterative<T>(BinaryNode<T>? root)
    {
        int levels = 0;
        var current = new Queue<BinaryNode<T>>();
        if (root is not null)
            current.Enqueue(root);
        while (current.Count > 0)
        {
            levels++;
            // exactly the nodes of this level
            for (int count = current.Count; count > 0; count--)
            {
                var node = current.Dequeue();
                if (node.Left is not null)
                    current.Enqueue(node.Left);
                if (node.Right is not null)
                    current.Enqueue(node.Right);
            }
        }
        return levels;
    }
}
