"""A binary min-heap and a priority queue built on it."""

from dataclasses import dataclass, field

from dsa.chapter11.elementary import Comparable


class BinaryHeap[T: Comparable]:
    """Min-heap in a list: the children of i are 2i + 1 and 2i +
    2; its parent is (i - 1) // 2.
    """

    def __init__(self) -> None:
        self._items: list[T] = []

    # O(log n)
    def push(self, item: T) -> None:
        self._items.append(item)
        i = len(self._items) - 1
        # sift up: swap with the parent while smaller
        while i > 0:
            parent = (i - 1) // 2
            if not self._items[i] < self._items[parent]:
                break
            self._items[i], self._items[parent] = (
                self._items[parent],
                self._items[i],
            )
            i = parent

    # O(log n)
    def pop(self) -> T:
        if not self._items:
            raise IndexError("the heap is empty")
        smallest = self._items[0]
        last = self._items.pop()
        if self._items:
            # the last leaf takes the root's place...
            self._items[0] = last
            # ...and sinks to where it belongs
            self._sift_down(0)
        return smallest

    def peek(self) -> T:  # O(1)
        if not self._items:
            raise IndexError("the heap is empty")
        return self._items[0]

    def size(self) -> int:
        return len(self._items)

    def is_empty(self) -> bool:
        return not self._items

    def _sift_down(self, i: int) -> None:
        n = len(self._items)
        while True:
            smallest = i
            for child in (2 * i + 1, 2 * i + 2):
                if (
                    child < n
                    and self._items[child]
                    < self._items[smallest]
                ):
                    smallest = child
            if smallest == i:
                return
            self._items[i], self._items[smallest] = (
                self._items[smallest],
                self._items[i],
            )
            i = smallest


@dataclass(order=True)
class _Entry:
    # (-priority, arrival): smaller goes first
    rank: tuple[int, int]
    name: str = field(compare=False)


class HeapJobQueue:
    """The job queue of chapter 10, now with O(log n) enqueue
    and dequeue.
    """

    def __init__(self) -> None:
        self._heap: BinaryHeap[_Entry] = BinaryHeap()
        self._arrivals = 0

    def enqueue(self, name: str, priority: int) -> None:
        self._heap.push(
            _Entry((-priority, self._arrivals), name)
        )
        # ties are served in arrival order
        self._arrivals += 1

    def dequeue(self) -> str:
        return self._heap.pop().name

    def is_empty(self) -> bool:
        return self._heap.is_empty()
