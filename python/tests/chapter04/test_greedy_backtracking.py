import itertools

import pytest

from dsa.chapter04.backtracking import (
    knapsack,
    min_coins,
    n_queens,
)
from dsa.chapter04.greedy import (
    COLONES,
    Item,
    Meeting,
    fractional_knapsack,
    greedy_change,
    greedy_knapsack_01,
    select_meetings,
)


def test_greedy_change_with_colones():
    assert sum(greedy_change(1385, COLONES)) == 1385
    assert greedy_change(0, COLONES) == []
    with pytest.raises(ValueError):
        greedy_change(3, COLONES)


@pytest.mark.parametrize("amount", range(0, 1000, 5))
def test_greedy_is_optimal_for_colones(amount):
    best = min_coins(amount, COLONES)
    assert best is not None
    assert len(greedy_change(amount, COLONES)) == len(best)


def test_min_coins():
    assert min_coins(6, [4, 3, 1]) == [3, 3]
    assert min_coins(7, [2, 4]) is None
    assert min_coins(0, [1]) == []


def _no_overlap(chosen):
    ordered = sorted(chosen, key=lambda m: m.start)
    return all(
        a.end <= b.start for a, b in itertools.pairwise(ordered)
    )


def test_select_meetings_is_optimal_by_brute_force():
    meetings = [
        Meeting("a", 1, 3), Meeting("b", 2, 5),
        Meeting("c", 0, 7), Meeting("d", 4, 6),
        Meeting("e", 3, 8), Meeting("f", 5, 9),
        Meeting("g", 6, 10), Meeting("h", 9, 12),
    ]  # fmt: skip
    chosen = select_meetings(meetings)
    assert _no_overlap(chosen)
    best = max(
        len(combo)
        for k in range(len(meetings) + 1)
        for combo in itertools.combinations(meetings, k)
        if _no_overlap(combo)
    )
    assert len(chosen) == best


def test_fractional_knapsack():
    tools = [
        Item("drill", 8, 56),
        Item("saw", 15, 90),
        Item("toolbox", 25, 125),
    ]
    assert fractional_knapsack(tools, 40) == 231
    assert fractional_knapsack(tools, 0) == 0
    assert fractional_knapsack(tools, 100) == 271


def test_greedy_01_is_not_optimal_but_backtracking_is():
    tools = [
        Item("drill", 8, 56),
        Item("saw", 15, 90),
        Item("toolbox", 25, 125),
    ]
    greedy_value = sum(
        i.value for i in greedy_knapsack_01(tools, 40)
    )
    best_value, chosen = knapsack(tools, 40)
    assert greedy_value == 146
    assert best_value == 215
    assert sum(i.weight for i in chosen) <= 40


def _is_valid(columns):
    n = len(columns)
    return all(
        columns[a] != columns[b]
        and abs(columns[a] - columns[b]) != b - a
        for a in range(n)
        for b in range(a + 1, n)
    )


@pytest.mark.parametrize("n", [1, 4, 5, 6, 8])
def test_n_queens(n):
    solution = n_queens(n)
    assert (
        solution is not None
        and len(solution) == n
        and _is_valid(solution)
    )


@pytest.mark.parametrize("n", [2, 3])
def test_n_queens_without_solution(n):
    assert n_queens(n) is None


def test_greedy_change_rejects_zero_coin():
    with pytest.raises(ValueError):
        greedy_change(5, [0, 1])
