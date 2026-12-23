"""Section 11.3: selection sort, with swaps and with
counting."""

from dsa.chapter11.elementary import Comparable


def smallest_k[T: Comparable](
    items: list[T], k: int
) -> list[T]:
    """Only the first k passes of selection sort: the k smallest
    values, in order. O(k * n).
    """
    if k < 0:
        raise ValueError("k cannot be negative")
    items = items.copy()
    n = len(items)
    for i in range(min(k, n)):
        smallest = i
        for j in range(i + 1, n):
            if items[j] < items[smallest]:
                smallest = j
        items[i], items[smallest] = items[smallest], items[i]
    return items[:k]


def ranks[T: Comparable](items: list[T]) -> list[int]:
    """1-based place of each value in a ranking, with ties
    sharing the best place.
    """
    return [
        1 + sum(1 for other in items if value < other)
        for value in items
    ]
