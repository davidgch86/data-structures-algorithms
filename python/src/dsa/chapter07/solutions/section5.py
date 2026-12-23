"""Section 7.5: random pivots."""

import random

from dsa.chapter07.probabilistic import quickselect


def median(values: list[int], rng: random.Random) -> float:
    """Median with quickselect: the middle value, or the mean of
    the two middle values.
    """
    n = len(values)
    if n % 2 == 1:
        return quickselect(values, n // 2, rng)
    return (
        quickselect(values, n // 2 - 1, rng)
        + quickselect(values, n // 2, rng)
    ) / 2


def randomized_quicksort(
    values: list[int], rng: random.Random
) -> list[int]:
    if len(values) <= 1:
        return list(values)
    pivot = rng.choice(values)
    smaller = [v for v in values if v < pivot]
    equal = [v for v in values if v == pivot]
    larger = [v for v in values if v > pivot]
    return (
        randomized_quicksort(smaller, rng)
        + equal
        + randomized_quicksort(larger, rng)
    )
