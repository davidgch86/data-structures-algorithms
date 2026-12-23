"""Efficient sorting: Shell sort, merge sort, quicksort and heap
sort.
"""

from dsa.chapter11.elementary import Comparable, SortStats


def shell_sort[T: Comparable](items: list[T]) -> SortStats:
    """Insertion sort on items that are gap apart, with gaps 1,
    4, 13, 40... from large to small.
    """
    stats = SortStats()
    n = len(items)
    gap = 1
    while gap < n // 3:
        # Knuth's sequence: 1, 4, 13, 40, 121...
        gap = 3 * gap + 1
    while gap >= 1:
        # insertion sort, but jumping by gap
        for i in range(gap, n):
            value = items[i]
            j = i
            while j >= gap:
                stats.comparisons += 1
                if not value < items[j - gap]:
                    break
                items[j] = items[j - gap]
                stats.moves += 1
                j -= gap
            items[j] = value
        gap //= 3
    return stats


def merge_sort[T: Comparable](items: list[T]) -> SortStats:
    """Sort each half, then merge the two sorted halves. Always
    O(n log n); needs an extra list.
    """
    stats = SortStats()
    _merge_sort(items, 0, len(items), stats)
    return stats


def _merge_sort[T: Comparable](
    items: list[T], low: int, high: int, stats: SortStats
) -> None:
    # zero or one item: already sorted
    if high - low < 2:
        return
    mid = (low + high) // 2
    _merge_sort(items, low, mid, stats)
    _merge_sort(items, mid, high, stats)
    left, right = items[low:mid], items[mid:high]
    i = j = 0
    k = low
    while i < len(left) and j < len(right):
        stats.comparisons += 1
        if right[j] < left[i]:
            items[k] = right[j]
            j += 1
        # ties take the left one: stable
        else:
            items[k] = left[i]
            i += 1
        k += 1
        stats.moves += 1
    # one of them is already empty
    for value in left[i:] + right[j:]:
        items[k] = value
        k += 1
        stats.moves += 1


def quicksort[T: Comparable](items: list[T]) -> SortStats:
    """Put a pivot in its final place, smaller items left and
    larger right; repeat on each side.
    """
    stats = SortStats()
    _quicksort(items, 0, len(items) - 1, stats)
    return stats


def _quicksort[T: Comparable](
    items: list[T], low: int, high: int, stats: SortStats
) -> None:
    while low < high:
        p = _partition(items, low, high, stats)
        # recurse on the smaller side, loop on the larger: the
        # call stack never gets deeper than log2(n)
        if p - low < high - p:
            _quicksort(items, low, p - 1, stats)
            low = p + 1
        else:
            _quicksort(items, p + 1, high, stats)
            high = p - 1


def _partition[T: Comparable](
    items: list[T], low: int, high: int, stats: SortStats
) -> int:
    """Lomuto partition with the middle item as pivot. Returns
    the pivot's final position.
    """
    mid = (low + high) // 2
    # park the pivot at the end
    items[mid], items[high] = items[high], items[mid]
    pivot = items[high]
    # items[low:store] are < pivot
    store = low
    for i in range(low, high):
        stats.comparisons += 1
        if items[i] < pivot:
            items[i], items[store] = items[store], items[i]
            stats.moves += 1
            store += 1
    items[store], items[high] = items[high], items[store]
    stats.moves += 1
    return store


def heap_sort[T: Comparable](items: list[T]) -> SortStats:
    """Turn the list into a max-heap, then move the largest to
    the end, one at a time.
    """
    stats = SortStats()
    n = len(items)
    # heapify: fix every parent, bottom up
    for i in range(n // 2 - 1, -1, -1):
        _sift_down(items, i, n, stats)
    for end in range(n - 1, 0, -1):
        # the largest goes to its final place
        items[0], items[end] = items[end], items[0]
        stats.moves += 1
        _sift_down(items, 0, end, stats)
    return stats


def _sift_down[T: Comparable](
    items: list[T], i: int, size: int, stats: SortStats
) -> None:
    """Move items[i] down until it is larger than both children
    (max-heap).
    """
    while True:
        largest = i
        for child in (2 * i + 1, 2 * i + 2):
            if child < size:
                stats.comparisons += 1
                if items[largest] < items[child]:
                    largest = child
        if largest == i:
            return
        items[i], items[largest] = items[largest], items[i]
        stats.moves += 1
        i = largest
