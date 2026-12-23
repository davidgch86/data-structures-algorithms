"""Section 14.3: binary search trees."""

from dsa.chapter11.elementary import Comparable
from dsa.chapter14.binary_tree import BinaryNode


def closest_value(
    root: BinaryNode[int] | None, target: int
) -> int:
    """Value of a BST closest to target; in a tie, the smaller
    one. Goes down a single branch.
    """
    if root is None:
        raise ValueError("the tree is empty")
    best = root.value
    node: BinaryNode[int] | None = root
    while node is not None:
        distance = abs(node.value - target)
        # ties go to the smaller value
        if (distance, node.value) < (abs(best - target), best):
            best = node.value
        if node.value == target:
            break
        node = node.left if target < node.value else node.right
    return best


def parent_of[T: Comparable](
    node: BinaryNode[T] | None, value: T
) -> T | None:
    """Value of the parent of value in a BST, found recursively;
    None for the root or if absent.
    """
    if node is None:
        return None
    child = node.left if value < node.value else node.right
    if child is None or (
        not value < node.value and not node.value < value
    ):
        # value is absent, or it is this node
        return None
    if not value < child.value and not child.value < value:
        # the child is value: node is the parent
        return node.value
    return parent_of(child, value)
