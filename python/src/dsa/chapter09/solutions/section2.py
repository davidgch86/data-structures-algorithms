"""Section 9.2: nodes."""

from collections.abc import Iterable

from ..singly_linked_list import Node


def build_chain[T](items: Iterable[T]) -> Node[T] | None:
    """Exercise 9.2.1: build a chain of nodes and return its
    first node.
    """
    head: Node[T] | None = None
    tail: Node[T] | None = None
    for item in items:
        new_node = Node(item)
        if tail is None:
            head = tail = new_node
        else:
            tail.next = new_node
            tail = new_node
    return head


def chain_length[T](head: Node[T] | None) -> int:
    """Exercise 9.2.2: count the nodes in a chain."""
    count = 0
    current = head
    while current is not None:
        count += 1
        current = current.next
    return count


def chain_to_string[T](head: Node[T] | None) -> str:
    """Exercise 9.2.3: "a -> b -> c", or "(empty)" for an empty
    chain.
    """
    parts: list[str] = []
    current = head
    while current is not None:
        parts.append(str(current.data))
        current = current.next
    return " -> ".join(parts) if parts else "(empty)"
