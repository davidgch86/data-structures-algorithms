"""Compare the elementary and the efficient sorts on the same
data.
"""

from dsa.chapter11.elementary import insertion_sort
from dsa.chapter11.measure import Measurement, Sorter, measure
from dsa.chapter12.efficient import (
    heap_sort,
    merge_sort,
    quicksort,
    shell_sort,
)

SORTS: dict[str, Sorter] = {
    "insertion": insertion_sort,
    "shell": shell_sort,
    "merge": merge_sort,
    "quick": quicksort,
    "heap": heap_sort,
}


def compare_sorts(data: list[int]) -> list[Measurement]:
    return [
        measure(name, sort, data)
        for name, sort in SORTS.items()
    ]
