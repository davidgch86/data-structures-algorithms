"""Chapter 14 challenges."""

from dsa.chapter11.elementary import Comparable
from dsa.chapter14.binary_tree import BinaryNode


def lowest_common_ancestor[T: Comparable](
    node: BinaryNode[T] | None, a: T, b: T
) -> T | None:
    """In a BST, the first node where a and b go to different
    sides (or one of them is found).
    """
    while node is not None:
        if a < node.value and b < node.value:
            node = node.left
        elif node.value < a and node.value < b:
            node = node.right
        else:
            return node.value
    return None


def balanced_from_sorted[T](
    values: list[T],
) -> BinaryNode[T] | None:
    """The middle value becomes the root; each half becomes a
    subtree. Height is about log n.
    """
    if not values:
        return None
    mid = len(values) // 2
    return BinaryNode(
        values[mid],
        balanced_from_sorted(values[:mid]),
        balanced_from_sorted(values[mid + 1 :]),
    )


def mirror[T](node: BinaryNode[T] | None) -> None:
    """Swap the left and right children of every node."""
    if node is None:
        return
    node.left, node.right = node.right, node.left
    mirror(node.left)
    mirror(node.right)
