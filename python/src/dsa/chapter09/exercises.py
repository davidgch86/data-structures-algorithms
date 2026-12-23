"""Worked exercises from chapter 9: operations written outside
the list class.
"""

from collections.abc import Hashable

from .circular_linked_list import CircularLinkedList
from .singly_linked_list import Node, SinglyLinkedList


def are_equal[T](
    a: SinglyLinkedList[T], b: SinglyLinkedList[T]
) -> bool:
    x, y = a.head, b.head
    while x is not None and y is not None:
        if x.data != y.data:
            return False
        x, y = x.next, y.next
    # both must end at the same time
    return x is None and y is None


def remove_duplicates[T: Hashable](
    items: SinglyLinkedList[T],
) -> SinglyLinkedList[T]:
    seen: set[T] = set()
    result = SinglyLinkedList[T]()
    for item in items:
        if item not in seen:
            seen.add(item)
            result.add_last(item)
    return result


def recursive_sum(node: Node[int] | None) -> int:
    if node is None:  # base case: empty list
        return 0
    return node.data + recursive_sum(node.next)


def merge_sorted(
    a: SinglyLinkedList[int], b: SinglyLinkedList[int]
) -> SinglyLinkedList[int]:
    result = SinglyLinkedList[int]()
    x, y = a.head, b.head
    while x is not None and y is not None:
        if x.data <= y.data:
            result.add_last(x.data)
            x = x.next
        else:
            result.add_last(y.data)
            y = y.next
    rest = x if x is not None else y
    while rest is not None:
        result.add_last(rest.data)
        rest = rest.next
    return result


def josephus(n: int, k: int) -> int:
    if k < 1:
        raise ValueError("k must be at least 1")
    circle = CircularLinkedList(range(1, n + 1))
    while len(circle) > 1:
        for _ in range(k - 1):
            circle.rotate()
        circle.remove_at(0)
    return next(iter(circle))
