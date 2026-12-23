"""Sequential and binary search."""

from dsa.chapter11.elementary import Comparable


def linear_search[T](items: list[T], target: T) -> int:
    """Look at every item until target appears. O(n). Returns
    its index or -1.
    """
    for i, value in enumerate(items):
        if value == target:
            return i
    return -1


def binary_search[T: Comparable](
    items: list[T], target: T
) -> int:
    """Halve the search range of a SORTED list on every step.
    O(log n). Returns an index or -1.
    """
    low, high = 0, len(items) - 1
    while low <= high:
        mid = (low + high) // 2
        if items[mid] < target:
            # target can only be to the right
            low = mid + 1
        elif target < items[mid]:
            # target can only be to the left
            high = mid - 1
        else:
            return mid
    return -1


def lower_bound[T: Comparable](
    items: list[T], target: T
) -> int:
    """First position whose value is not smaller than target
    (where target would be inserted).
    """
    # the answer is in [low, high]
    low, high = 0, len(items)
    while low < high:
        mid = (low + high) // 2
        if items[mid] < target:
            low = mid + 1
        else:
            high = mid
    return low
