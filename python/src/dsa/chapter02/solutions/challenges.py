"""Chapter 2 challenges."""

from collections.abc import Callable
from functools import partial

from dsa.chapter02.timing import time_it


def timing_table(
    algorithms: dict[str, Callable[[list[int]], object]],
    sizes: list[int],
) -> list[dict[str, float]]:
    rows: list[dict[str, float]] = []
    for n in sizes:
        row: dict[str, float] = {"n": n}
        for name, algorithm in algorithms.items():
            row[name] = time_it(
                partial(algorithm, list(range(n)))
            )
        rows.append(row)
    return rows


def crossover(
    f: Callable[[int], float],
    g: Callable[[int], float],
    limit: int = 1_000_000,
) -> int:
    """Smallest n where f(n) becomes larger than g(n) and stays
    larger up to limit.
    """
    answer = -1
    for n in range(1, limit + 1):
        if f(n) > g(n):
            if answer == -1:
                answer = n
        else:
            answer = -1
    return answer
