"""Section 13.2: binary search."""

from dsa.chapter13.searching import lower_bound


def count_occurrences(items: list[int], target: int) -> int:
    """How many times target appears in a sorted list, in O(log
    n).
    """
    return lower_bound(items, target + 1) - lower_bound(
        items, target
    )


def integer_sqrt(n: int) -> int:
    """Largest r with r * r <= n, searching the answer instead
    of a list.
    """
    if n < 0:
        raise ValueError("n must not be negative")
    low, high = 0, n
    while low < high:
        # round up so the range always shrinks
        mid = (low + high + 1) // 2
        if mid * mid <= n:
            low = mid
        else:
            high = mid - 1
    return low
