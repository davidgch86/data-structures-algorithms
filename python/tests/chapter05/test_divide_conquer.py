import random
from itertools import pairwise

import pytest

from dsa.chapter05.divide_conquer import (
    binary_search,
    fast_power,
    hanoi,
    max_subarray,
    max_value,
    merge,
    merge_sort,
)
from dsa.chapter05.solutions.section4 import is_valid_solution


def brute_max_subarray(values):
    return max(
        sum(values[i:j])
        for i in range(len(values))
        for j in range(i + 1, len(values) + 1)
    )


@pytest.mark.parametrize("seed", range(20))
def test_max_value_matches_builtin(seed):
    rng = random.Random(seed)
    values = [
        rng.randint(-100, 100)
        for _ in range(rng.randint(1, 40))
    ]
    assert max_value(values) == max(values)


def test_binary_search_finds_every_value_and_misses_the_rest():
    values = list(range(0, 100, 3))
    for index, value in enumerate(values):
        assert binary_search(values, value) == index
    for missing in (-1, 1, 50, 100):
        assert binary_search(values, missing) == -1
    assert binary_search([], 5) == -1


@pytest.mark.parametrize("base", [0, 1, 2, 3, -2, 10])
@pytest.mark.parametrize("exponent", range(0, 20))
def test_fast_power(base, exponent):
    assert fast_power(base, exponent) == base**exponent


@pytest.mark.parametrize("n", range(0, 11))
def test_hanoi_has_2_to_the_n_minus_1_valid_moves(n):
    moves = hanoi(n, "A", "C", "B")
    assert len(moves) == 2**n - 1
    assert is_valid_solution(n, moves)


def test_merge():
    assert merge([], []) == []
    assert merge([1, 3], []) == [1, 3]
    assert merge([1, 1, 5], [1, 2]) == [1, 1, 1, 2, 5]


@pytest.mark.parametrize("seed", range(20))
def test_merge_sort_matches_sorted(seed):
    rng = random.Random(seed)
    values = [
        rng.randint(-50, 50) for _ in range(rng.randint(0, 60))
    ]
    result = merge_sort(values)
    assert result == sorted(values)
    assert all(a <= b for a, b in pairwise(result))


@pytest.mark.parametrize("seed", range(30))
def test_max_subarray_matches_brute_force(seed):
    rng = random.Random(seed)
    values = [
        rng.randint(-20, 20) for _ in range(rng.randint(1, 25))
    ]
    assert max_subarray(values) == brute_max_subarray(values)


def test_max_subarray_all_negative():
    assert max_subarray([-5, -2, -8]) == -2


@pytest.mark.parametrize("solve", [max_value, max_subarray])
def test_empty_list_is_rejected(solve):
    with pytest.raises(ValueError):
        solve([])
    assert solve([-3]) == -3
