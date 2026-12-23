namespace Dsa.Chapter14.Solutions;

/// <summary>Section 14.1: tree vocabulary.</summary>
public static class Section1
{
    /// <summary>Nodes without children.</summary>
    public static int CountLeaves<T>(TreeNode<T>? node) =>
        node is null ? 0
        : node.Children.Count == 0 ? 1
        : node.Children.Sum(CountLeaves);
    /// <summary>
    /// Level of the first node holding value (the root is level
    /// 1), or 0 if it is not there.
    /// </summary>
    public static int LevelOf<T>(
        TreeNode<T>? node,
        T value,
        int level = 1
    )
    {
        if (node is null)
            return 0;
        if (
            EqualityComparer<T>.Default.Equals(
                node.Value,
                value
            )
        )
            return level;
        foreach (var child in node.Children)
        {
            int found = LevelOf(child, value, level + 1);
            if (found > 0)
                return found;
        }
        return 0;
    }
}
