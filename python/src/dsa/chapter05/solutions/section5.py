"""Section 5.5: merge sort."""

from collections.abc import Callable

from dsa.chapter05.divide_conquer import merge


def merge_sort_by[T](
    values: list[T], key: Callable[[T], int]
) -> list[T]:
    """Stable merge sort that compares key(value) instead of the
    values.
    """
    if len(values) <= 1:
        return list(values)
    middle = len(values) // 2
    left = merge_sort_by(values[:middle], key)
    right = merge_sort_by(values[middle:], key)
    result: list[T] = []
    i = j = 0
    while i < len(left) and j < len(right):
        # <= keeps equal keys in order
        if key(left[i]) <= key(right[j]):
            result.append(left[i])
            i += 1
        else:
            result.append(right[j])
            j += 1
    return result + left[i:] + right[j:]


def merge_three(
    a: list[int], b: list[int], c: list[int]
) -> list[int]:
    """Merge three sorted lists by merging twice."""
    return merge(merge(a, b), c)
