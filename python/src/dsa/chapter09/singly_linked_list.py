"""Singly linked list."""

from collections.abc import Iterable, Iterator
from dataclasses import dataclass


@dataclass(slots=True)
class Node[T]:
    data: T  # what it stores
    next: "Node[T] | None" = None  # what it points to


class SinglyLinkedList[T]:
    """Singly linked list that keeps references to its head and
    tail.
    """

    def __init__(self, items: Iterable[T] = ()) -> None:
        self.head: Node[T] | None = None
        self.tail: Node[T] | None = None
        self._count = 0
        for item in items:
            self.add_last(item)

    def __len__(self) -> int:  # len(my_list)
        return self._count

    def __iter__(self) -> Iterator[T]:  # for item in my_list
        current = self.head
        while current is not None:
            yield current.data
            current = current.next

    # item in my_list
    def __contains__(self, item: object) -> bool:
        return self.index_of(item) != -1

    def __repr__(self) -> str:
        return (
            "[" + " -> ".join(repr(item) for item in self) + "]"
        )

    def is_empty(self) -> bool:
        return self._count == 0

    def add_first(self, item: T) -> None:  # O(1)
        self.head = Node(item, self.head)
        # if it was empty, the new node is also the tail
        if self.tail is None:
            self.tail = self.head
        self._count += 1

    # O(1) thanks to the tail
    def add_last(self, item: T) -> None:
        new_node = Node(item)
        if self.tail is None:
            self.head = self.tail = new_node
        else:
            self.tail.next = new_node
            self.tail = new_node
        self._count += 1

    def insert(self, index: int, item: T) -> None:  # O(n)
        if not 0 <= index <= self._count:
            raise IndexError("index out of range")
        if index == 0:
            self.add_first(item)
        elif index == self._count:
            self.add_last(item)
        else:
            previous = self._node_at(index - 1)
            previous.next = Node(item, previous.next)
            self._count += 1

    def remove_first(self) -> T:  # O(1)
        if self.head is None:
            raise IndexError("remove from empty list")
        item = self.head.data
        self.head = self.head.next
        if self.head is None:
            self.tail = None
        self._count -= 1
        return item

    # O(n): we must find the second-to-last node
    def remove_last(self) -> T:
        if self.head is None or self.tail is None:
            raise IndexError("remove from empty list")
        if self.head is self.tail:
            return self.remove_first()
        previous = self.head
        while previous.next is not self.tail:
            assert previous.next is not None
            previous = previous.next
        item = self.tail.data
        previous.next = None
        self.tail = previous
        self._count -= 1
        return item

    def remove(self, item: T) -> bool:  # O(n)
        """Remove the first occurrence of item. Return True if
        it was found.
        """
        previous: Node[T] | None = None
        current = self.head
        while current is not None and current.data != item:
            previous, current = current, current.next
        if current is None:  # not found
            return False
        if previous is None:  # it was the head
            self.remove_first()
            return True
        previous.next = current.next  # skip over it
        if current is self.tail:  # don't forget the tail!
            self.tail = previous
        self._count -= 1
        return True

    def index_of(self, item: object) -> int:  # O(n)
        for index, current in enumerate(self):
            if current == item:
                return index
        return -1  # not found

    def get(self, index: int) -> T:  # O(n)
        return self._node_at(index).data

    def _node_at(self, index: int) -> Node[T]:
        if not 0 <= index < self._count:
            raise IndexError("index out of range")
        current = self.head
        for _ in range(index):
            assert current is not None
            current = current.next
        assert current is not None
        return current
