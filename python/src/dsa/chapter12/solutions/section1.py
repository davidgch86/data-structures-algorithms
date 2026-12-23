"""Section 12.1: Shell sort."""

from dsa.chapter11.elementary import Comparable


def shell_sort_with_gaps[T: Comparable](
    items: list[T], gaps: list[int]
) -> int:
    """Shell sort with any decreasing list of gaps ending in 1;
    returns the comparisons.
    """
    if not gaps or gaps[-1] != 1:
        raise ValueError("the last gap must be 1")
    comparisons = 0
    for gap in gaps:
        for i in range(gap, len(items)):
            value = items[i]
            j = i
            while j >= gap:
                comparisons += 1
                if not value < items[j - gap]:
                    break
                items[j] = items[j - gap]
                j -= gap
            items[j] = value
    return comparisons


def shell_gaps(n: int) -> list[int]:
    """Shell's original gaps: n // 2, n // 4, ..., 1."""
    gaps = []
    gap = n // 2
    while gap > 0:
        gaps.append(gap)
        gap //= 2
    return gaps or [1]


def is_h_sorted[T: Comparable](items: list[T], h: int) -> bool:
    """True if every item is not smaller than the one h places
    before it.
    """
    if h < 1:
        raise ValueError("h must be at least 1")
    return all(
        not items[i] < items[i - h]
        for i in range(h, len(items))
    )
