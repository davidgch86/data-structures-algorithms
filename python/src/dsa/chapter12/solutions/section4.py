"""Section 12.4: the heap and the priority queue."""

from dsa.chapter11.elementary import Comparable
from dsa.chapter12.heap import BinaryHeap


def k_largest[T: Comparable](items: list[T], k: int) -> list[T]:
    """Keep a min-heap with the k largest seen so far: O(n log
    k). Largest first.
    """
    if k <= 0:
        return []
    heap: BinaryHeap[T] = BinaryHeap()
    for value in items:
        heap.push(value)
        if heap.size() > k:
            # drop the smallest of the k + 1
            heap.pop()
    result = [heap.pop() for _ in range(heap.size())]
    return result[::-1]


def merge_k_sorted(lists: list[list[int]]) -> list[int]:
    """Merge k sorted lists with a heap of (value, list index,
    position).
    """
    heap: BinaryHeap[tuple[int, int, int]] = BinaryHeap()
    for i, values in enumerate(lists):
        if values:
            heap.push((values[0], i, 0))
    result = []
    while not heap.is_empty():
        value, i, pos = heap.pop()
        result.append(value)
        if pos + 1 < len(lists[i]):
            heap.push((lists[i][pos + 1], i, pos + 1))
    return result
