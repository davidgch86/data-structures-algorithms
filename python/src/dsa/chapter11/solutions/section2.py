"""Section 11.2: bubble, improved bubble and sinking sort."""

from dsa.chapter11.elementary import Comparable, SortStats


def sinking_sort_descending[T: Comparable](
    items: list[T],
) -> None:
    """Same passes as the sinking sort, with the comparison
    turned around.
    """
    for end in range(len(items) - 1, 0, -1):
        for i in range(end):
            if items[i] < items[i + 1]:
                items[i], items[i + 1] = items[i + 1], items[i]


def cocktail_sort[T: Comparable](items: list[T]) -> SortStats:
    """Alternate a sinking pass (left to right) and a bubble
    pass (right to left).
    """
    stats = SortStats()
    start, end = 0, len(items) - 1
    swapped = True
    while swapped and start < end:
        swapped = False
        # sink the largest to the end
        for i in range(start, end):
            stats.comparisons += 1
            if items[i + 1] < items[i]:
                items[i], items[i + 1] = items[i + 1], items[i]
                stats.moves += 1
                swapped = True
        end -= 1
        # lift the smallest to the front
        for i in range(end, start, -1):
            stats.comparisons += 1
            if items[i] < items[i - 1]:
                items[i], items[i - 1] = items[i - 1], items[i]
                stats.moves += 1
                swapped = True
        start += 1
    return stats
