"""Binary search tree: smaller values to the left, larger to the
right.
"""

from dsa.chapter11.elementary import Comparable
from dsa.chapter14.binary_tree import BinaryNode, inorder


class BinarySearchTree[T: Comparable]:
    def __init__(self) -> None:
        self.root: BinaryNode[T] | None = None
        self._size = 0

    # O(height)
    def insert(self, value: T) -> None:
        self.root = self._insert(self.root, value)

    def _insert(
        self, node: BinaryNode[T] | None, value: T
    ) -> BinaryNode[T]:
        if node is None:
            self._size += 1
            # found the empty spot
            return BinaryNode(value)
        if value < node.value:
            node.left = self._insert(node.left, value)
        elif node.value < value:
            node.right = self._insert(node.right, value)
        # equal: already there, nothing to do
        return node

    # O(height)
    def contains(self, value: T) -> bool:
        node = self.root
        while node is not None:
            if value < node.value:
                node = node.left
            elif node.value < value:
                node = node.right
            else:
                return True
        return False

    def minimum(self) -> T:
        if self.root is None:
            raise ValueError("the tree is empty")
        node = self.root
        # the smallest is the leftmost
        while node.left is not None:
            node = node.left
        return node.value

    def maximum(self) -> T:
        if self.root is None:
            raise ValueError("the tree is empty")
        node = self.root
        # the largest is the rightmost
        while node.right is not None:
            node = node.right
        return node.value

    # O(height)
    def remove(self, value: T) -> None:
        self.root = self._remove(self.root, value)

    def _remove(
        self, node: BinaryNode[T] | None, value: T
    ) -> BinaryNode[T] | None:
        if node is None:
            raise KeyError(value)
        if value < node.value:
            node.left = self._remove(node.left, value)
        elif node.value < value:
            node.right = self._remove(node.right, value)
        # zero or one child: lift the child
        elif node.left is None or node.right is None:
            self._size -= 1
            return (
                node.left
                if node.left is not None
                else node.right
            )
        # two children: take the successor's value
        else:
            successor = node.right
            while successor.left is not None:
                successor = successor.left
            node.value = successor.value
            node.right = self._remove(
                node.right, successor.value
            )
        return node

    def size(self) -> int:
        return self._size

    def to_list(self) -> list[T]:
        """The values in order: an in-order traversal of a BST
        is sorted.
        """
        return inorder(self.root)
