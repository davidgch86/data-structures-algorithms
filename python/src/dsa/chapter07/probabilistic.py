"""Probabilistic algorithms: let chance make some of the
decisions.
"""

import random


def estimate_pi(samples: int, rng: random.Random) -> float:
    """Numerical: throw random points at a square and count
    those inside the circle.
    """
    inside = 0
    for _ in range(samples):
        # a random point in the unit square
        x, y = rng.random(), rng.random()
        # inside the quarter circle
        if x * x + y * y <= 1:
            inside += 1
    return 4 * inside / samples


def is_probably_prime(
    n: int, rounds: int, rng: random.Random
) -> bool:
    """Monte Carlo (Miller-Rabin): False is always right; True
    is wrong with tiny probability.
    """
    if rounds < 1:
        raise ValueError("at least one round is needed")
    if n < 2:
        return False
    for p in (2, 3, 5, 7):
        if n % p == 0:
            return n == p
    d, s = n - 1, 0
    # write n - 1 as d * 2**s with d odd
    while d % 2 == 0:
        d //= 2
        s += 1
    for _ in range(rounds):
        a = rng.randrange(2, n - 1)
        x = pow(a, d, n)
        if x in (1, n - 1):
            continue
        for _ in range(s - 1):
            x = x * x % n
            if x == n - 1:
                break
        else:
            # a is a witness: n is surely composite
            return False
    # no witness found: n is probably prime
    return True


def queens_las_vegas(
    n: int, rng: random.Random
) -> list[int] | None:
    """Las Vegas: place each queen in a random safe column;
    report failure if stuck.
    """
    columns: list[int] = []
    for row in range(n):
        safe = [
            col
            for col in range(n)
            if all(
                col != c and abs(col - c) != row - r
                for r, c in enumerate(columns)
            )
        ]
        if not safe:
            # stuck: admit failure, never a wrong answer
            return None
        columns.append(rng.choice(safe))
    return columns


def solve_queens(
    n: int, rng: random.Random
) -> tuple[list[int], int]:
    """Repeat the Las Vegas attempt until it succeeds; also
    return how many attempts it took.
    """
    if n < 1 or n in (2, 3):
        raise ValueError(f"no solution for {n} queens")
    attempts = 0
    while True:
        attempts += 1
        solution = queens_las_vegas(n, rng)
        if solution is not None:
            return solution, attempts


def quickselect(
    values: list[int], k: int, rng: random.Random
) -> int:
    """The k-th smallest value (k = 0 is the minimum), in
    expected O(n) time.
    """
    # a random pivot: no input is always bad
    pivot = rng.choice(values)
    smaller = [v for v in values if v < pivot]
    equal = [v for v in values if v == pivot]
    if k < len(smaller):
        return quickselect(smaller, k, rng)
    if k < len(smaller) + len(equal):
        return pivot
    larger = [v for v in values if v > pivot]
    return quickselect(
        larger, k - len(smaller) - len(equal), rng
    )


def is_valid_queens(columns: list[int]) -> bool:
    n = len(columns)
    return all(
        columns[a] != columns[b]
        and abs(columns[a] - columns[b]) != b - a
        for a in range(n)
        for b in range(a + 1, n)
    )
