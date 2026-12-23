import random
from itertools import combinations
from math import comb

import pytest

from dsa.chapter04.backtracking import (
    knapsack as knapsack_backtracking,
)
from dsa.chapter04.backtracking import (
    min_coins as min_coins_backtracking,
)
from dsa.chapter04.greedy import Item
from dsa.chapter06.dynamic import (
    fibonacci_cached,
    fibonacci_memo,
    fibonacci_table,
    fibonacci_two_values,
    grid_paths,
    knapsack,
    lcs,
    longest_snake,
    min_coins,
)


def is_subsequence(small, big):
    it = iter(big)
    return all(ch in it for ch in small)


def test_fibonacci_versions_agree():
    expected = [0, 1, 1, 2, 3, 5, 8, 13, 21, 34]
    for n in range(10):
        assert (
            fibonacci_memo(n)
            == fibonacci_cached(n)
            == fibonacci_table(n)
            == expected[n]
        )
        assert fibonacci_two_values(n) == expected[n]
    assert (
        fibonacci_table(90)
        == fibonacci_two_values(90)
        == 2880067194370816120
    )


@pytest.mark.parametrize(
    "coins",
    [[4, 3, 1], [1, 7, 10], [2, 5], [500, 100, 50, 25, 10, 5]],
)
def test_min_coins_matches_backtracking(coins):
    for amount in range(0, 40):
        expected = min_coins_backtracking(amount, coins)
        assert min_coins(amount, coins) == (
            None if expected is None else len(expected)
        )


@pytest.mark.parametrize(
    ("rows", "cols"), [(1, 1), (1, 5), (3, 3), (4, 7), (10, 10)]
)
def test_grid_paths_is_a_binomial(rows, cols):
    assert grid_paths(rows, cols) == comb(
        rows + cols - 2, rows - 1
    )


@pytest.mark.parametrize("seed", range(15))
def test_knapsack_matches_backtracking(seed):
    rng = random.Random(seed)
    count = rng.randint(1, 9)
    items = [
        Item(f"i{k}", rng.randint(1, 12), rng.randint(1, 30))
        for k in range(count)
    ]
    capacity = rng.randint(0, 30)
    value, chosen = knapsack(items, capacity)
    assert value == knapsack_backtracking(items, capacity)[0]
    assert sum(i.weight for i in chosen) <= capacity
    assert sum(i.value for i in chosen) == value


@pytest.mark.parametrize("seed", range(20))
def test_lcs_is_a_longest_common_subsequence(seed):
    rng = random.Random(seed)
    a = "".join(
        rng.choice("ACGT") for _ in range(rng.randint(0, 8))
    )
    b = "".join(
        rng.choice("ACGT") for _ in range(rng.randint(0, 8))
    )
    result = lcs(a, b)
    assert is_subsequence(result, a) and is_subsequence(
        result, b
    )
    brute = max(
        (
            k
            for k in range(len(a) + 1)
            for c in combinations(a, k)
            if is_subsequence(c, b)
        ),
        default=0,
    )
    assert len(result) == brute


def test_longest_snake_is_valid():
    grid = [[1, 2, 3], [5, 4, 4], [6, 5, 3]]
    snake = longest_snake(grid)
    assert snake == [1, 2, 3, 4, 3] or len(snake) == 5
    assert longest_snake([[7]]) == [7]
    assert len(longest_snake([[1, 3], [5, 7]])) == 1


def test_knapsack_rejects_fractional_weights():
    items = [Item("a", 2.9, 10), Item("b", 2.9, 10)]
    with pytest.raises(ValueError):
        knapsack(items, 4)
