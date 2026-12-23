"""Elementary sorting: bubble, improved bubble, sinking,
selection and insertion.
"""

from dataclasses import dataclass
from typing import Any, Protocol


class Comparable(Protocol):
    def __lt__(self, other: Any, /) -> bool: ...


@dataclass
class SortStats:
    comparisons: int = 0
    # swaps, or shifts in insertion sort
    moves: int = 0


def bubble_sort[T: Comparable](items: list[T]) -> SortStats:
    """Each pass walks right to left and lifts the smallest
    remaining value to the front.
    """
    stats = SortStats()
    n = len(items)
    # items[:start] is already in place
    for start in range(n - 1):
        for i in range(n - 1, start, -1):
            stats.comparisons += 1
            if items[i] < items[i - 1]:
                items[i], items[i - 1] = items[i - 1], items[i]
                stats.moves += 1
    return stats


def improved_bubble_sort[T: Comparable](
    items: list[T],
) -> SortStats:
    """Bubble sort that stops as soon as a whole pass makes no
    swaps.
    """
    stats = SortStats()
    n = len(items)
    start = 0
    swapped = True
    while swapped and start < n - 1:
        swapped = False
        for i in range(n - 1, start, -1):
            stats.comparisons += 1
            if items[i] < items[i - 1]:
                items[i], items[i - 1] = items[i - 1], items[i]
                stats.moves += 1
                swapped = True
        start += 1
    return stats


def sinking_sort[T: Comparable](items: list[T]) -> SortStats:
    """Each pass walks left to right and sinks the largest
    remaining value to the end.
    """
    stats = SortStats()
    # items[end + 1:] is already in place
    for end in range(len(items) - 1, 0, -1):
        for i in range(end):
            stats.comparisons += 1
            if items[i + 1] < items[i]:
                items[i], items[i + 1] = items[i + 1], items[i]
                stats.moves += 1
    return stats


def selection_sort[T: Comparable](items: list[T]) -> SortStats:
    """Find the smallest remaining value and swap it into place:
    at most n - 1 swaps.
    """
    stats = SortStats()
    n = len(items)
    for i in range(n - 1):
        smallest = i
        for j in range(i + 1, n):
            stats.comparisons += 1
            if items[j] < items[smallest]:
                smallest = j
        if smallest != i:
            items[i], items[smallest] = (
                items[smallest],
                items[i],
            )
            stats.moves += 1
    return stats


def counting_selection_sort[T: Comparable](
    items: list[T],
) -> SortStats:
    """Each value's final position is the number of values that
    must go before it.
    """
    stats = SortStats()
    n = len(items)
    position = [0] * n
    for i in range(n):
        for j in range(i + 1, n):
            stats.comparisons += 1
            if items[j] < items[i]:
                # items[j] goes before items[i]
                position[i] += 1
            else:
                # ties keep their order: i before j
                position[j] += 1
    result = items.copy()
    for i, value in enumerate(items):
        result[position[i]] = value
    items[:] = result
    return stats


def insertion_sort[T: Comparable](items: list[T]) -> SortStats:
    """Take each value and slide it left until it reaches its
    place among the ones before it.
    """
    stats = SortStats()
    for i in range(1, len(items)):
        value = items[i]
        j = i - 1
        while j >= 0:
            stats.comparisons += 1
            if not value < items[j]:
                break
            # shift right to make room
            items[j + 1] = items[j]
            stats.moves += 1
            j -= 1
        items[j + 1] = value
    return stats


def sinking_passes[T: Comparable](
    items: list[T],
) -> list[list[T]]:
    """A copy of the list after each pass of the sinking sort,
    to watch it work.
    """
    items = items.copy()
    passes = []
    for end in range(len(items) - 1, 0, -1):
        for i in range(end):
            if items[i + 1] < items[i]:
                items[i], items[i + 1] = items[i + 1], items[i]
        passes.append(items.copy())
    return passes
