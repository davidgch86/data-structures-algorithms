"""Section 11.1: what sorting means and how to measure it."""

from dsa.chapter11.elementary import Comparable


def is_sorted[T: Comparable](items: list[T]) -> bool:
    """True if no value is smaller than the one before it: n - 1
    comparisons.
    """
    return all(
        not items[i] < items[i - 1]
        for i in range(1, len(items))
    )


def count_inversions[T: Comparable](items: list[T]) -> int:
    """Pairs i < j with items[j] < items[i]: 0 when sorted, n(n
    - 1)/2 when reversed.
    """
    n = len(items)
    return sum(
        1
        for i in range(n)
        for j in range(i + 1, n)
        if items[j] < items[i]
    )
