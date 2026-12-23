"""Section 9.3: singly linked list."""

from ..singly_linked_list import Node, SinglyLinkedList


def reverse[T](items: SinglyLinkedList[T]) -> None:
    """Exercise 9.3.1: reverse the list in place in O(n) without
    creating nodes.
    """
    previous = None
    current = items.head
    items.tail = items.head
    while current is not None:
        following = current.next
        current.next = previous  # turn the arrow around
        previous = current
        current = following
    items.head = previous


def sublist[T](
    items: SinglyLinkedList[T], start: int, end: int
) -> SinglyLinkedList[T]:
    """Exercise 9.3.2: new list with the items from start
    (inclusive) to end (exclusive).
    """
    if not 0 <= start <= end <= len(items):
        raise IndexError("invalid range")
    result = SinglyLinkedList[T]()
    for index, item in enumerate(items):
        if index >= end:
            break
        if index >= start:
            result.add_last(item)
    return result


def remove_all[T](items: SinglyLinkedList[T], item: T) -> int:
    """Exercise 9.3.3: remove every occurrence of item and
    return how many were removed.
    """
    removed = 0
    while items.remove(item):
        removed += 1
    return removed


def middle[T](items: SinglyLinkedList[T]) -> T:
    """Exercise 9.3.4: middle item in one pass (slow and fast
    pointers).

    With an even count it returns the second of the two middle
    items.
    """
    if items.head is None:
        raise IndexError("middle of empty list")
    slow: Node[T] | None = items.head
    fast: Node[T] | None = items.head
    while fast is not None and fast.next is not None:
        assert slow is not None
        slow = slow.next
        fast = fast.next.next
    assert slow is not None
    return slow.data
