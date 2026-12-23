"""Section 12.5: heap sort."""

from dsa.chapter11.elementary import Comparable
from dsa.chapter12.heap import BinaryHeap


def is_max_heap[T: Comparable](items: list[T]) -> bool:
    """True if no child is larger than its parent."""
    return all(
        not items[(i - 1) // 2] < items[i]
        for i in range(1, len(items))
    )


def heap_sort_with_heap[T: Comparable](
    items: list[T],
) -> list[T]:
    """The simple version: push everything into a min-heap and
    pop it all. Uses O(n) extra space.
    """
    heap: BinaryHeap[T] = BinaryHeap()
    for value in items:
        heap.push(value)
    return [heap.pop() for _ in range(heap.size())]
