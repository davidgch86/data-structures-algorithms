"""General trees and their measures: height, weight and
degree."""

from dataclasses import dataclass, field


@dataclass
class TreeNode[T]:
    value: T
    children: "list[TreeNode[T]]" = field(default_factory=list)


def tree_height[T](node: TreeNode[T] | None) -> int:
    """Number of levels: 0 for an empty tree, 1 for a lone
    root."""
    if node is None:
        return 0
    return 1 + max(
        (tree_height(child) for child in node.children),
        default=0,
    )


def tree_weight[T](node: TreeNode[T] | None) -> int:
    """Number of nodes: the weights of the subtrees plus one."""
    if node is None:
        return 0
    return 1 + sum(
        tree_weight(child) for child in node.children
    )


def tree_degree[T](node: TreeNode[T] | None) -> int:
    """Largest number of children that any node has."""
    if node is None:
        return 0
    return max(
        [len(node.children)]
        + [tree_degree(child) for child in node.children]
    )
