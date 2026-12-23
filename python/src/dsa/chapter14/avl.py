"""AVL tree: a binary search tree that rotates to keep both
sides of every node balanced.
"""

from dataclasses import dataclass

from dsa.chapter11.elementary import Comparable


@dataclass
class AVLNode[T]:
    value: T
    left: "AVLNode[T] | None" = None
    right: "AVLNode[T] | None" = None
    height: int = 1


def _height[T](node: AVLNode[T] | None) -> int:
    return node.height if node is not None else 0


def _update[T](node: AVLNode[T]) -> None:
    node.height = 1 + max(
        _height(node.left), _height(node.right)
    )


def balance_factor[T](node: AVLNode[T]) -> int:
    """Height of the left side minus height of the right side;
    AVL keeps it in -1, 0 or 1.
    """
    return _height(node.left) - _height(node.right)


def rotate_right[T](top: AVLNode[T]) -> AVLNode[T]:
    """The left child goes up; the old top becomes its right
    child.
    """
    child = top.left
    assert child is not None
    # the middle subtree changes parent
    top.left = child.right
    child.right = top
    _update(top)
    _update(child)
    return child


def rotate_left[T](top: AVLNode[T]) -> AVLNode[T]:
    """The right child goes up; the old top becomes its left
    child.
    """
    child = top.right
    assert child is not None
    top.right = child.left
    child.left = top
    _update(top)
    _update(child)
    return child


class AVLTree[T: Comparable]:
    def __init__(self) -> None:
        self.root: AVLNode[T] | None = None
        # a log, to follow what happened
        self.rotations: list[str] = []

    # O(log n), always
    def insert(self, value: T) -> None:
        self.root = self._insert(self.root, value)

    def _insert(
        self, node: AVLNode[T] | None, value: T
    ) -> AVLNode[T]:
        if node is None:
            return AVLNode(value)
        if value < node.value:
            node.left = self._insert(node.left, value)
        elif node.value < value:
            node.right = self._insert(node.right, value)
        else:
            return node
        _update(node)
        return self._rebalance(node)

    def _rebalance(self, node: AVLNode[T]) -> AVLNode[T]:
        balance = balance_factor(node)
        # too tall on the left
        if balance > 1:
            assert node.left is not None
            # left-right case: first fix the child
            if balance_factor(node.left) < 0:
                node.left = rotate_left(node.left)
                self.rotations.append(
                    f"double right at {node.value}"
                )
            else:
                self.rotations.append(f"right at {node.value}")
            return rotate_right(node)
        # too tall on the right
        if balance < -1:
            assert node.right is not None
            # right-left case
            if balance_factor(node.right) > 0:
                node.right = rotate_right(node.right)
                self.rotations.append(
                    f"double left at {node.value}"
                )
            else:
                self.rotations.append(f"left at {node.value}")
            return rotate_left(node)
        return node

    def preorder(self) -> list[T]:
        result: list[T] = []
        pending = [self.root] if self.root else []
        # an explicit stack instead of recursion
        while pending:
            node = pending.pop()
            result.append(node.value)
            # right first, so left comes out first
            for child in (node.right, node.left):
                if child is not None:
                    pending.append(child)
        return result

    def height(self) -> int:
        return _height(self.root)
