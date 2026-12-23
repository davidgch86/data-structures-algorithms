"""The queue ADT: linked nodes, a circular array, and a simple
priority queue.
"""

from dataclasses import dataclass


@dataclass
class QueueNode[T]:
    value: T
    next: "QueueNode[T] | None" = None


class LinkedQueue[T]:
    """Items enter at the tail and leave from the head."""

    def __init__(self) -> None:
        # leaves first
        self._head: QueueNode[T] | None = None
        # entered last
        self._tail: QueueNode[T] | None = None
        self._size = 0

    def enqueue(self, item: T) -> None:  # O(1)
        node = QueueNode(item)
        if self._tail is None:
            self._head = node
        else:
            self._tail.next = node
        self._tail = node
        self._size += 1

    def dequeue(self) -> T:  # O(1)
        if self._head is None:
            raise IndexError("the queue is empty")
        item = self._head.value
        self._head = self._head.next
        # it was the only one
        if self._head is None:
            self._tail = None
        self._size -= 1
        return item

    def is_empty(self) -> bool:
        return self._size == 0

    def size(self) -> int:
        return self._size


class CircularQueue[T]:
    """A fixed array used as a ring: when an index reaches the
    end, it goes back to 0.
    """

    def __init__(self, capacity: int) -> None:
        self._items: list[T | None] = [None] * capacity
        # index of the first item
        self._front = 0
        self._size = 0

    def enqueue(self, item: T) -> None:  # O(1)
        if self.is_full():
            raise OverflowError("the queue is full")
        # wrap around
        back = (self._front + self._size) % len(self._items)
        self._items[back] = item
        self._size += 1

    def dequeue(self) -> T:  # O(1)
        if self._size == 0:
            raise IndexError("the queue is empty")
        item = self._items[self._front]
        assert item is not None
        self._items[self._front] = None
        # wrap around
        self._front = (self._front + 1) % len(self._items)
        self._size -= 1
        return item

    def is_empty(self) -> bool:
        return self._size == 0

    def is_full(self) -> bool:
        return self._size == len(self._items)

    def size(self) -> int:
        return self._size


@dataclass(frozen=True)
class Job:
    name: str
    # larger number: more urgent
    priority: int


class JobQueue:
    """Priority queue kept in order: the most urgent job is
    always at the front.
    """

    def __init__(self) -> None:
        self._jobs: list[Job] = []

    # O(n): find its place
    def enqueue(self, job: Job) -> None:
        position = len(self._jobs)
        for i, other in enumerate(self._jobs):
            # strictly greater: ties keep arrival order
            if job.priority > other.priority:
                position = i
                break
        self._jobs.insert(position, job)

    # O(n) with a Python list, see the text
    def dequeue(self) -> Job:
        if not self._jobs:
            raise IndexError("the queue is empty")
        return self._jobs.pop(0)

    def names(self) -> list[str]:
        return [job.name for job in self._jobs]
