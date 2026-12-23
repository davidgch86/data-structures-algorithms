import math
import random

import pytest

from dsa.chapter07.probabilistic import (
    estimate_pi,
    is_probably_prime,
    is_valid_queens,
    queens_las_vegas,
    quickselect,
    solve_queens,
)


def is_prime(n):
    return n >= 2 and all(
        n % d for d in range(2, math.isqrt(n) + 1)
    )


def test_estimate_pi_gets_closer_with_more_samples():
    rng = random.Random(1)
    assert abs(estimate_pi(200_000, rng) - math.pi) < 0.02


def test_miller_rabin_matches_trial_division():
    rng = random.Random(2)
    for n in range(0, 3000):
        assert is_probably_prime(n, 10, rng) == is_prime(n)


@pytest.mark.parametrize(
    "carmichael", [561, 1105, 1729, 2465, 2821, 6601, 8911]
)
def test_miller_rabin_is_not_fooled_by_carmichael_numbers(
    carmichael,
):
    assert not is_probably_prime(
        carmichael, 20, random.Random(3)
    )


def test_las_vegas_never_returns_a_wrong_board():
    rng = random.Random(4)
    for _ in range(300):
        board = queens_las_vegas(8, rng)
        assert board is None or is_valid_queens(board)


@pytest.mark.parametrize("n", [1, 4, 5, 6, 8, 10])
def test_solve_queens_always_ends_with_a_valid_board(n):
    board, attempts = solve_queens(n, random.Random(n))
    assert (
        len(board) == n
        and is_valid_queens(board)
        and attempts >= 1
    )


@pytest.mark.parametrize("seed", range(20))
def test_quickselect_matches_sorting(seed):
    rng = random.Random(seed)
    values = [
        rng.randint(0, 50) for _ in range(rng.randint(1, 40))
    ]
    for k in range(len(values)):
        assert quickselect(values, k, rng) == sorted(values)[k]


def test_is_probably_prime_rejects_zero_rounds():
    with pytest.raises(ValueError):
        is_probably_prime(97, 0, random.Random(1))


@pytest.mark.parametrize("n", [-1, 0, 2, 3])
def test_solve_queens_rejects_impossible_boards(n):
    with pytest.raises(ValueError):
        solve_queens(n, random.Random(1))
