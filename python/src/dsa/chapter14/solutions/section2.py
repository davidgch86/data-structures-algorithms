"""Section 14.2: binary trees and traversals."""

from collections import deque

from dsa.chapter14.binary_tree import BinaryNode


def preorder_iterative[T](
    root: BinaryNode[T] | None,
) -> list[T]:
    """Pre-order without recursion: our own stack does the job
    of the call stack.
    """
    result: list[T] = []
    pending = [root] if root else []
    while pending:
        node = pending.pop()
        result.append(node.value)
        # pushed first, so it comes out last
        if node.right is not None:
            pending.append(node.right)
        if node.left is not None:
            pending.append(node.left)
    return result


def height_iterative[T](root: BinaryNode[T] | None) -> int:
    """Count the levels by walking the tree one whole level at a
    time.
    """
    levels = 0
    current = deque([root] if root else [])
    while current:
        levels += 1
        # exactly the nodes of this level
        for _ in range(len(current)):
            node = current.popleft()
            for child in (node.left, node.right):
                if child is not None:
                    current.append(child)
    return levels
