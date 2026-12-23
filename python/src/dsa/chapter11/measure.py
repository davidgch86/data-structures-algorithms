"""Run several sorting methods on the same data and compare
their work.
"""

import time
from collections.abc import Callable
from dataclasses import dataclass

from dsa.chapter11.elementary import (
    SortStats,
    bubble_sort,
    counting_selection_sort,
    improved_bubble_sort,
    insertion_sort,
    selection_sort,
    sinking_sort,
)

type Sorter = Callable[[list[int]], SortStats]

SORTS: dict[str, Sorter] = {
    "bubble": bubble_sort,
    "improved bubble": improved_bubble_sort,
    "sinking": sinking_sort,
    "selection": selection_sort,
    "counting selection": counting_selection_sort,
    "insertion": insertion_sort,
}


@dataclass(frozen=True)
class Measurement:
    name: str
    comparisons: int
    moves: int
    seconds: float


def measure(
    name: str, sort: Sorter, data: list[int]
) -> Measurement:
    """Sort a copy of data, so every method gets exactly the
    same input.
    """
    items = data.copy()
    start = time.perf_counter()
    stats = sort(items)
    seconds = time.perf_counter() - start
    assert items == sorted(data), f"{name} did not sort"
    return Measurement(
        name, stats.comparisons, stats.moves, seconds
    )


def compare_sorts(data: list[int]) -> list[Measurement]:
    return [
        measure(name, sort, data)
        for name, sort in SORTS.items()
    ]
