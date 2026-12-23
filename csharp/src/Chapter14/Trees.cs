namespace Dsa.Chapter14;
/// <summary>
/// A node of a general tree: any number of children.
/// </summary>
public sealed class TreeNode<T>(
    T value,
    params TreeNode<T>[] children
)
{
    public T Value { get; } = value;
    public List<TreeNode<T>> Children { get; } = [.. children];
}
/// <summary>
/// General trees and their measures: height, weight and degree.
/// </summary>
public static class Trees
{
    /// <summary>
    /// Number of levels: 0 for an empty tree, 1 for a lone
    /// root.
    /// </summary>
    public static int Height<T>(TreeNode<T>? node) =>
        node is null
            ? 0
            : 1
                + node.Children.Select(Height)
                    .DefaultIfEmpty(0)
                    .Max();
    /// <summary>
    /// Number of nodes: the weights of the subtrees plus one.
    /// </summary>
    public static int Weight<T>(TreeNode<T>? node) =>
        node is null ? 0 : 1 + node.Children.Sum(Weight);
    /// <summary>
    /// Largest number of children that any node has.
    /// </summary>
    public static int Degree<T>(TreeNode<T>? node) =>
        node is null
            ? 0
            : node
                .Children.Select(Degree)
                .Append(node.Children.Count)
                .Max();
}
