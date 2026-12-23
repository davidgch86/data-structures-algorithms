"""Section 11.5: comparing the methods."""

import random

from dsa.chapter11.measure import SORTS, Sorter


def best_and_worst(sort: Sorter, n: int) -> tuple[int, int]:
    """Comparisons on an already sorted list and on a reversed
    one.
    """
    return sort(list(range(n))).comparisons, sort(
        list(range(n, 0, -1))
    ).comparisons


def fewest_moves(n: int, seed: int) -> str:
    """Name of the method with the fewest moves on a random list
    without repeated values.
    """
    data = random.Random(seed).sample(range(10 * n), n)
    return min(
        SORTS, key=lambda name: SORTS[name](data.copy()).moves
    )
