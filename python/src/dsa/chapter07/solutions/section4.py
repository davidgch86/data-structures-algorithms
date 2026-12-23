"""Section 7.4: Las Vegas algorithms."""

import random

from dsa.chapter07.probabilistic import solve_queens


def average_attempts(
    n: int, trials: int, rng: random.Random
) -> float:
    """Average number of Las Vegas attempts needed to place n
    queens.
    """
    return (
        sum(solve_queens(n, rng)[1] for _ in range(trials))
        / trials
    )


def find_repeated(values: list[int], rng: random.Random) -> int:
    """Half of the list is the same value: pick random pairs
    until two equal ones meet.
    """
    if len(set(values)) == len(values):
        raise ValueError("no value repeats")
    while True:
        i, j = (
            rng.randrange(len(values)),
            rng.randrange(len(values)),
        )
        if i != j and values[i] == values[j]:
            return values[i]
