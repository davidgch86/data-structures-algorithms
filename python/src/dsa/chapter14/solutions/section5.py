"""Section 14.5: AVL trees."""

from functools import cache

from dsa.chapter11.elementary import Comparable
from dsa.chapter14.binary_tree import BinaryNode, height
from dsa.chapter14.solutions.section4 import is_bst


def is_avl[T: Comparable](root: BinaryNode[T] | None) -> bool:
    """A BST where, at every node, the two sides differ in
    height by at most one.
    """

    def balanced(node: BinaryNode[T] | None) -> bool:
        if node is None:
            return True
        return (
            abs(height(node.left) - height(node.right)) <= 1
            and balanced(node.left)
            and balanced(node.right)
        )

    return is_bst(root) and balanced(root)


@cache
def min_avl_nodes(h: int) -> int:
    """Fewest nodes an AVL tree of height h can have: N(h) = 1 +
    N(h - 1) + N(h - 2).
    """
    if h <= 1:
        return max(h, 0)
    return 1 + min_avl_nodes(h - 1) + min_avl_nodes(h - 2)
