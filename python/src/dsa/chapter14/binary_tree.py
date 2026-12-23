"""Binary tree nodes and the four classic traversals."""

from collections import deque
from dataclasses import dataclass


@dataclass
class BinaryNode[T]:
    value: T
    left: "BinaryNode[T] | None" = None
    right: "BinaryNode[T] | None" = None


def preorder[T](node: BinaryNode[T] | None) -> list[T]:
    """Root, then left subtree, then right subtree."""
    result: list[T] = []

    def visit(node: BinaryNode[T] | None) -> None:
        if node is not None:
            result.append(node.value)
            visit(node.left)
            visit(node.right)

    visit(node)
    return result


def inorder[T](node: BinaryNode[T] | None) -> list[T]:
    """Left subtree, then root, then right subtree."""
    result: list[T] = []

    def visit(node: BinaryNode[T] | None) -> None:
        if node is not None:
            visit(node.left)
            result.append(node.value)
            visit(node.right)

    visit(node)
    return result


def postorder[T](node: BinaryNode[T] | None) -> list[T]:
    """Left subtree, then right subtree, then root."""
    result: list[T] = []

    def visit(node: BinaryNode[T] | None) -> None:
        if node is not None:
            visit(node.left)
            visit(node.right)
            result.append(node.value)

    visit(node)
    return result


def level_order[T](root: BinaryNode[T] | None) -> list[T]:
    """Level by level, left to right, with a queue (breadth-
    first, as in chapter 10).
    """
    result: list[T] = []
    pending = deque([root] if root else [])
    while pending:
        node = pending.popleft()
        result.append(node.value)
        for child in (node.left, node.right):
            if child is not None:
                pending.append(child)
    return result


def height[T](node: BinaryNode[T] | None) -> int:
    """Number of levels: 0 for an empty tree."""
    if node is None:
        return 0
    return 1 + max(height(node.left), height(node.right))
