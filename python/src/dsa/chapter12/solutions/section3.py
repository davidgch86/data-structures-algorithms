"""Section 12.3: quicksort."""

from dsa.chapter11.elementary import Comparable


def three_way_partition[T: Comparable](
    items: list[T], pivot: T
) -> tuple[int, int]:
    """Dutch national flag: items[:lt] < pivot, items[lt:gt] ==
    pivot, items[gt:] > pivot.
    """
    lt, i, gt = 0, 0, len(items)
    while i < gt:
        if items[i] < pivot:
            items[lt], items[i] = items[i], items[lt]
            lt += 1
            i += 1
        elif pivot < items[i]:
            gt -= 1
            items[gt], items[i] = items[i], items[gt]
        else:
            i += 1
    return lt, gt


def three_way_quicksort[T: Comparable](items: list[T]) -> None:
    """Quicksort that groups all copies of the pivot at once:
    fast with many repeated values.
    """
    if len(items) < 2:
        return
    pivot = items[len(items) // 2]
    lt, gt = three_way_partition(items, pivot)
    left, right = items[:lt], items[gt:]
    three_way_quicksort(left)
    three_way_quicksort(right)
    items[:lt], items[gt:] = left, right
