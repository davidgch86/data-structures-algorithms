"""Chapter 12 challenges."""

from dsa.chapter11.elementary import Comparable, insertion_sort
from dsa.chapter12.heap import BinaryHeap


class RunningMedian:
    """Median of a stream of numbers: a max-heap for the lower
    half, a min-heap for the upper.
    """

    def __init__(self) -> None:
        # stores negated values: a max-heap
        self._low: BinaryHeap[float] = BinaryHeap()
        self._high: BinaryHeap[float] = BinaryHeap()

    def add(self, value: float) -> None:
        if self._low.is_empty() or value <= -self._low.peek():
            self._low.push(-value)
        else:
            self._high.push(value)
        # rebalance: sizes differ by at most 1
        if self._low.size() > self._high.size() + 1:
            self._high.push(-self._low.pop())
        elif self._high.size() > self._low.size():
            self._low.push(-self._high.pop())

    def median(self) -> float:
        if self._low.is_empty():
            raise IndexError("no values yet")
        if self._low.size() > self._high.size():
            return -self._low.peek()
        return (-self._low.peek() + self._high.peek()) / 2


def sort_nearly_sorted(items: list[int], k: int) -> list[int]:
    """Every item is at most k places from its final spot: a
    heap of k + 1 sorts it, O(n log k).
    """
    heap: BinaryHeap[int] = BinaryHeap()
    result = []
    for value in items:
        heap.push(value)
        if heap.size() > k:
            result.append(heap.pop())
    while not heap.is_empty():
        result.append(heap.pop())
    return result


def hybrid_quicksort[T: Comparable](
    items: list[T], cutoff: int = 16
) -> None:
    """Quicksort for large pieces, insertion sort once a piece
    is smaller than cutoff.
    """
    # fewer than cutoff items, and never fewer than 2
    if len(items) < max(cutoff, 2):
        insertion_sort(items)
        return
    pivot = items[len(items) // 2]
    smaller = [v for v in items if v < pivot]
    equal = [
        v for v in items if not v < pivot and not pivot < v
    ]
    larger = [v for v in items if pivot < v]
    hybrid_quicksort(smaller, cutoff)
    hybrid_quicksort(larger, cutoff)
    items[:] = smaller + equal + larger
