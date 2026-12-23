"""Section 9.5: circular linked list."""

from collections.abc import Iterable, Iterator

from ..circular_linked_list import CircularLinkedList
from ..doubly_linked_list import DoublyNode


def elimination_order(n: int, k: int) -> list[int]:
    """Exercise 9.5.1: order in which people leave the Josephus
    circle.
    """
    circle = CircularLinkedList(range(1, n + 1))
    order: list[int] = []
    while len(circle) > 0:
        for _ in range(k - 1):
            circle.rotate()
        order.append(circle.remove_at(0))
    return order


def round_robin(
    tasks: dict[str, int], quantum: int
) -> list[str]:
    """Exercise 9.5.2: order in which tasks finish when each
    gets `quantum` units per turn.
    """
    if quantum < 1:
        raise ValueError("quantum must be at least 1")
    queue = CircularLinkedList(tasks.items())
    finished: list[str] = []
    while len(queue) > 0:
        name, remaining = queue.remove_at(0)
        remaining -= quantum
        if remaining <= 0:
            finished.append(name)
        else:
            # back to the end of the circle
            queue.add_last((name, remaining))
    return finished


class CircularDoublyLinkedList[T]:
    """Exercise 9.5.3: circular doubly linked list."""

    def __init__(self, items: Iterable[T] = ()) -> None:
        self.head: DoublyNode[T] | None = None
        self._count = 0
        for item in items:
            self.insert_last(item)

    def __len__(self) -> int:
        return self._count

    def __iter__(self) -> Iterator[T]:
        current = self.head
        for _ in range(self._count):
            assert current is not None
            yield current.data
            current = current.next

    def __reversed__(self) -> Iterator[T]:
        current = (
            self.head.prev if self.head is not None else None
        )
        for _ in range(self._count):
            assert current is not None
            yield current.data
            current = current.prev

    def insert_first(self, item: T) -> None:
        self.insert_last(item)
        assert self.head is not None
        # the new last node becomes the head
        self.head = self.head.prev

    def insert_last(self, item: T) -> None:
        new_node = DoublyNode(item)
        if self.head is None:
            new_node.prev = new_node.next = new_node
            self.head = new_node
        else:
            last = self.head.prev
            assert last is not None
            new_node.prev, new_node.next = last, self.head
            last.next = new_node
            self.head.prev = new_node
        self._count += 1

    def remove_at(self, index: int) -> T:
        if self.head is None or not 0 <= index < self._count:
            raise IndexError("index out of range")
        target = self.head
        for _ in range(index):
            assert target.next is not None
            target = target.next
        if self._count == 1:
            self.head = None
        else:
            assert (
                target.prev is not None
                and target.next is not None
            )
            target.prev.next = target.next
            target.next.prev = target.prev
            if target is self.head:
                self.head = target.next
        self._count -= 1
        return target.data

    def __str__(self) -> str:
        return (
            " <-> ".join(str(item) for item in self)
            + " <-> (back to start)"
        )
