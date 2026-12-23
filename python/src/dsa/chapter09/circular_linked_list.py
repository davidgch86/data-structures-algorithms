"""Circular singly linked list."""

from collections.abc import Iterable, Iterator

from .singly_linked_list import Node


class CircularLinkedList[T]:
    """Circular list that only stores its tail: tail.next is the
    head.
    """

    def __init__(self, items: Iterable[T] = ()) -> None:
        self.tail: Node[T] | None = None
        self._count = 0
        for item in items:
            self.add_last(item)

    def __len__(self) -> int:
        return self._count

    def __iter__(self) -> Iterator[T]:
        if self.tail is None:
            return
        current = self.tail.next
        # count steps: we never reach None
        for _ in range(self._count):
            assert current is not None
            yield current.data
            current = current.next

    def add_first(self, item: T) -> None:  # O(1)
        new_node = Node(item)
        if self.tail is None:
            # a single node points to itself
            new_node.next = new_node
            self.tail = new_node
        else:
            new_node.next = self.tail.next
            self.tail.next = new_node
        self._count += 1

    def add_last(self, item: T) -> None:  # O(1)
        self.add_first(item)
        assert self.tail is not None
        # the new node becomes the tail
        self.tail = self.tail.next

    def rotate(self) -> None:  # O(1): next one's turn
        if self.tail is not None:
            self.tail = self.tail.next

    def remove_at(self, index: int) -> T:  # O(n)
        if self.tail is None or not 0 <= index < self._count:
            raise IndexError("index out of range")
        previous = self.tail
        for _ in range(index):
            assert previous.next is not None
            previous = previous.next
        target = previous.next
        assert target is not None
        if target is previous:  # it was the only node
            self.tail = None
        else:
            previous.next = target.next
            if target is self.tail:
                self.tail = previous
        self._count -= 1
        return target.data
