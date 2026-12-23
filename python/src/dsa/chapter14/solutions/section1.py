"""Section 14.1: tree vocabulary."""

from dsa.chapter14.trees import TreeNode


def count_leaves[T](node: TreeNode[T] | None) -> int:
    """Nodes without children."""
    if node is None:
        return 0
    if not node.children:
        return 1
    return sum(count_leaves(child) for child in node.children)


def level_of[T](
    node: TreeNode[T] | None, value: T, level: int = 1
) -> int:
    """Level of the first node holding value (the root is level
    1), or 0 if it is not there.
    """
    if node is None:
        return 0
    if node.value == value:
        return level
    for child in node.children:
        found = level_of(child, value, level + 1)
        if found:
            return found
    return 0
