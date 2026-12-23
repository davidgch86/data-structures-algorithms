"""Section 2.2: measuring with a stopwatch."""

from functools import partial

from dsa.chapter02.algorithms import linear_search
from dsa.chapter02.timing import time_it


def measure_linear_search(
    sizes: list[int],
) -> list[tuple[int, float]]:
    results: list[tuple[int, float]] = []
    for n in sizes:
        data = list(range(n))
        # worst case: not found
        seconds = time_it(partial(linear_search, data, -1))
        results.append((n, seconds))
    return results
