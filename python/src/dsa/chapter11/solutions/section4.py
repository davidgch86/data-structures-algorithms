"""Section 11.4: insertion sort."""

from dsa.chapter11.elementary import Comparable


def insert_sorted[T: Comparable](
    items: list[T], value: T
) -> None:
    """Add value to an already sorted list, keeping it sorted:
    one step of insertion sort.
    """
    items.append(value)
    j = len(items) - 2
    while j >= 0 and value < items[j]:
        items[j + 1] = items[j]
        j -= 1
    items[j + 1] = value


def binary_insertion_sort[T: Comparable](items: list[T]) -> int:
    """Insertion sort that finds each place with binary search;
    returns the comparisons.
    """
    comparisons = 0
    for i in range(1, len(items)):
        value = items[i]
        # the place is somewhere in [low, high]
        low, high = 0, i
        while low < high:
            mid = (low + high) // 2
            comparisons += 1
            if value < items[mid]:
                high = mid
            else:
                # equal values go after: stable
                low = mid + 1
        # the shifts are still O(n)
        items[low + 1 : i + 1] = items[low:i]
        items[low] = value
    return comparisons
