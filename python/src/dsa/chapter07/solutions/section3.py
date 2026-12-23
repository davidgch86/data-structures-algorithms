"""Section 7.3: Monte Carlo algorithms."""

import random


def fermat_test(
    n: int, rounds: int, rng: random.Random
) -> bool:
    """Probably prime if a**(n-1) % n == 1 for random a.
    Carmichael numbers fool it.
    """
    if rounds < 1:
        raise ValueError("at least one round is needed")
    if n < 4:
        return n in (2, 3)
    for _ in range(rounds):
        a = rng.randrange(2, n - 1)
        if pow(a, n - 1, n) != 1:
            return False
    return True


def freivalds(
    a: list[list[int]],
    b: list[list[int]],
    c: list[list[int]],
    rounds: int,
    rng: random.Random,
) -> bool:
    """Monte Carlo check of a * b == c in O(n^2) per round
    instead of O(n^3).
    """
    if rounds < 1:
        raise ValueError("at least one round is needed")
    n = len(a)

    def times(m: list[list[int]], v: list[int]) -> list[int]:
        return [
            sum(m[i][k] * v[k] for k in range(n))
            for i in range(n)
        ]

    for _ in range(rounds):
        r = [rng.randint(0, 1) for _ in range(n)]
        if times(a, times(b, r)) != times(c, r):
            # surely different
            return False
    # probably equal
    return True
