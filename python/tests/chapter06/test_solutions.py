import random

import pytest

from dsa.chapter04.solutions.section4 import (
    first_greedy_failure,
)
from dsa.chapter06.dynamic import fibonacci_table, longest_snake
from dsa.chapter06.solutions.challenges import (
    edit_distance,
    first_greedy_failure_dp,
    longest_increasing_subsequence,
)
from dsa.chapter06.solutions.section1 import (
    climb_stairs,
    tribonacci,
)
from dsa.chapter06.solutions.section2 import (
    climb_stairs_table,
    max_non_adjacent_sum,
)
from dsa.chapter06.solutions.section3 import (
    coin_ways,
    min_coins_list,
)
from dsa.chapter06.solutions.section4 import (
    grid_paths_blocked,
    min_path_sum,
)
from dsa.chapter06.solutions.section5 import (
    knapsack_one_row,
    unbounded_knapsack,
)
from dsa.chapter06.solutions.section6 import (
    lcs_length,
    longest_common_substring,
)
from dsa.chapter06.solutions.section7 import (
    longest_snake_length,
)


def test_climb_stairs():
    for n in range(0, 30):
        assert (
            climb_stairs(n)
            == climb_stairs_table(n)
            == fibonacci_table(n + 1)
        )


def test_tribonacci():
    assert [tribonacci(n) for n in range(10)] == [
        0,
        0,
        1,
        1,
        2,
        4,
        7,
        13,
        24,
        44,
    ]


def test_max_non_adjacent_sum():
    assert max_non_adjacent_sum([]) == 0
    assert max_non_adjacent_sum([5]) == 5
    assert max_non_adjacent_sum([4, 10, 3, 1, 8]) == 18
    assert max_non_adjacent_sum([5, 1, 1, 5]) == 10


def test_coin_ways_and_list():
    assert coin_ways(100, [10, 25, 50]) == 6
    assert coin_ways(0, [3]) == 1
    assert coin_ways(3, [2]) == 0
    assert sorted(min_coins_list(6, [4, 3, 1])) == [3, 3]
    assert min_coins_list(7, [2, 4]) is None
    assert min_coins_list(0, [1]) == []


def test_grid_solutions():
    assert (
        grid_paths_blocked([[0, 0, 0], [0, 1, 0], [0, 0, 0]])
        == 2
    )
    assert grid_paths_blocked([[1, 0], [0, 0]]) == 0
    assert min_path_sum([[2, 4, 1], [3, 1, 6], [5, 2, 3]]) == 11
    assert min_path_sum([[5]]) == 5


@pytest.mark.parametrize("seed", range(10))
def test_knapsack_variants(seed):
    from dsa.chapter04.greedy import Item
    from dsa.chapter06.dynamic import knapsack

    rng = random.Random(seed)
    weights = [rng.randint(1, 10) for _ in range(6)]
    values = [rng.randint(1, 20) for _ in range(6)]
    items = [
        Item(str(k), w, v)
        for k, (w, v) in enumerate(
            zip(weights, values, strict=True)
        )
    ]
    assert (
        knapsack_one_row(weights, values, 20)
        == knapsack(items, 20)[0]
    )
    assert unbounded_knapsack(
        weights, values, 20
    ) >= knapsack_one_row(weights, values, 20)
    assert unbounded_knapsack([3], [5], 10) == 15


def test_lcs_solutions():
    assert lcs_length("GATTACA", "TACCAGA") == 4
    assert lcs_length("", "ABC") == 0
    assert (
        longest_common_substring("CARPINTERO", "PINTORESCO")
        == "PINT"
    )
    assert longest_common_substring("ABC", "XYZ") == ""


def test_snake_top_down_matches_bottom_up():
    rng = random.Random(1)
    for _ in range(20):
        grid = [
            [rng.randint(1, 4) for _ in range(5)]
            for _ in range(5)
        ]
        assert longest_snake_length(grid) == len(
            longest_snake(grid)
        )


def test_challenges():
    assert edit_distance("casa", "calle") == 3
    assert edit_distance("", "abc") == 3
    assert edit_distance("same", "same") == 0
    assert (
        longest_increasing_subsequence([7, 2, 8, 4, 5, 1, 9, 6])
        == 4
    )
    assert longest_increasing_subsequence([]) == 0
    assert first_greedy_failure_dp([4, 3, 1], 100) == 6
    assert first_greedy_failure_dp([1, 7, 10], 100) == 14
    colones = [
        5,
        10,
        25,
        50,
        100,
        500,
        1000,
        2000,
        5000,
        10000,
        20000,
        50000,
    ]
    assert first_greedy_failure_dp(colones, 100_000) is None


@pytest.mark.parametrize(
    "coins", [[4, 3], [5, 3], [9, 8], [4, 3, 1], [5, 2, 1]]
)
def test_both_greedy_checks_agree(coins):
    assert first_greedy_failure_dp(
        coins, 40
    ) == first_greedy_failure(coins, 40)


def test_greedy_can_get_stuck():
    # greedy takes a 4 and cannot pay the other 2
    assert first_greedy_failure_dp([4, 3], 20) == 6


def test_negative_inputs_are_rejected():
    with pytest.raises(ValueError):
        fibonacci_table(-5)
    with pytest.raises(ValueError):
        climb_stairs(-3)


def test_coin_ways_rejects_zero_coin():
    with pytest.raises(ValueError):
        coin_ways(5, [0, 1])
