"""Section 14.4: removing from a binary search tree."""

from dsa.chapter11.elementary import Comparable
from dsa.chapter14.binary_tree import BinaryNode


def is_bst[T: Comparable](
    node: BinaryNode[T] | None,
    low: T | None = None,
    high: T | None = None,
) -> bool:
    """Every value must sit strictly between the bounds that its
    ancestors impose.
    """
    if node is None:
        return True
    if (low is not None and not low < node.value) or (
        high is not None and not node.value < high
    ):
        return False
    return is_bst(node.left, low, node.value) and is_bst(
        node.right, node.value, high
    )


def floor[T: Comparable](
    node: BinaryNode[T] | None, value: T
) -> T | None:
    """Largest value in the BST that is not greater than value,
    or None.
    """
    best: T | None = None
    while node is not None:
        if value < node.value:
            node = node.left
        else:
            # a candidate; maybe a closer one is right
            best = node.value
            node = node.right
    return best
