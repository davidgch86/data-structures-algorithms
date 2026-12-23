"""Doubly linked list."""

from collections.abc import Iterable, Iterator
from dataclasses import dataclass


@dataclass(slots=True, eq=False)
class DoublyNode[T]:
    data: T
    prev: "DoublyNode[T] | None" = None
    next: "DoublyNode[T] | None" = None


class DoublyLinkedList[T]:
    """Doubly linked list: every node knows its previous and
    next node.
    """

    def __init__(self, items: Iterable[T] = ()) -> None:
        self.head: DoublyNode[T] | None = None
        self.tail: DoublyNode[T] | None = None
        self._count = 0
        for item in items:
            self.add_last(item)

    def __len__(self) -> int:
        return self._count

    def __iter__(self) -> Iterator[T]:
        current = self.head
        while current is not None:
            yield current.data
            current = current.next

    def __reversed__(self) -> Iterator[T]:  # reversed(my_list)
        current = self.tail
        while current is not None:
            yield current.data
            current = current.prev

    def __repr__(self) -> str:
        return (
            "["
            + " <-> ".join(repr(item) for item in self)
            + "]"
        )

    def add_first(self, item: T) -> None:  # O(1)
        new_node = DoublyNode(item, None, self.head)
        if self.head is None:
            self.tail = new_node
        else:
            self.head.prev = new_node
        self.head = new_node
        self._count += 1

    def add_last(self, item: T) -> None:  # O(1)
        new_node = DoublyNode(item, self.tail, None)
        if self.tail is None:
            self.head = new_node
        else:
            self.tail.next = new_node
        self.tail = new_node
        self._count += 1

    def _unlink(self, node: DoublyNode[T]) -> T:  # O(1)
        if node.prev is None:
            self.head = node.next
        else:
            node.prev.next = node.next
        if node.next is None:
            self.tail = node.prev
        else:
            node.next.prev = node.prev
        self._count -= 1
        return node.data

    def remove_first(self) -> T:  # O(1)
        if self.head is None:
            raise IndexError("remove from empty list")
        return self._unlink(self.head)

    # O(1), unlike the singly linked list
    def remove_last(self) -> T:
        if self.tail is None:
            raise IndexError("remove from empty list")
        return self._unlink(self.tail)

    # O(n) because of the search
    def remove(self, item: T) -> bool:
        current = self.head
        while current is not None:
            if current.data == item:
                self._unlink(current)
                return True
            current = current.next
        return False
