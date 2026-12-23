"""Section 7.1: randomness as a tool."""

import random


def two_dice_counts(
    rolls: int, rng: random.Random
) -> dict[int, int]:
    """How many times each sum from 2 to 12 appears when rolling
    two dice.
    """
    counts = dict.fromkeys(range(2, 13), 0)
    for _ in range(rolls):
        counts[rng.randint(1, 6) + rng.randint(1, 6)] += 1
    return counts


def fisher_yates(
    values: list[int], rng: random.Random
) -> list[int]:
    """A shuffled copy where every order is equally likely."""
    result = list(values)
    for i in range(len(result) - 1, 0, -1):
        # any position from 0 to i, i included
        j = rng.randint(0, i)
        result[i], result[j] = result[j], result[i]
    return result
