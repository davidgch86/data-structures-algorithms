"""Tools to measure running time experimentally."""

import time
from collections.abc import Callable
from functools import partial


def time_it(
    action: Callable[[], object], repeat: int = 5
) -> float:
    """Run action several times and return the best time in
    seconds.
    """
    if repeat < 1:
        raise ValueError("repeat must be at least 1")
    best = float("inf")
    for _ in range(repeat):
        start = time.perf_counter()
        action()
        best = min(best, time.perf_counter() - start)
    return best


def doubling_ratios(
    algorithm: Callable[[list[int]], object],
    start: int,
    rounds: int,
) -> list[float]:
    """Time the algorithm on sizes start, 2*start, 4*start...
    and return T(2n) / T(n).
    """
    ratios: list[float] = []
    previous = time_it(partial(algorithm, list(range(start))))
    n = start
    for _ in range(rounds):
        n *= 2
        current = time_it(partial(algorithm, list(range(n))))
        ratios.append(current / previous)
        previous = current
    return ratios
