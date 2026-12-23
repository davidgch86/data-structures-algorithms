import pytest

from dsa.chapter02.algorithms import (
    binary_search,
    find_max,
    has_duplicates,
    has_duplicates_fast,
    linear_search,
)
from dsa.chapter02.growth import GROWTH_FUNCTIONS, growth_row
from dsa.chapter02.step_counting import (
    binary_search_comparisons,
    halving_steps,
    has_duplicates_comparisons,
    linear_search_comparisons,
)
from dsa.chapter02.timing import doubling_ratios, time_it


def test_find_max():
    assert find_max([3, 9, 2, 7]) == 9
    assert find_max([-5]) == -5
    with pytest.raises(ValueError):
        find_max([])


@pytest.mark.parametrize(
    "search", [linear_search, binary_search]
)
def test_searches_find_every_position(search):
    items = [2, 4, 6, 8, 10]
    for index, value in enumerate(items):
        assert search(items, value) == index
    assert search(items, 5) == -1
    assert search([], 1) == -1


@pytest.mark.parametrize(
    "check", [has_duplicates, has_duplicates_fast]
)
def test_duplicate_checks(check):
    assert check([1, 2, 3, 2])
    assert not check([1, 2, 3])
    assert not check([])


def test_comparison_counts_match_the_formulas():
    for n in [1, 10, 100]:
        data = list(range(n))
        assert linear_search_comparisons(data, -1) == n
        assert (
            has_duplicates_comparisons(data) == n * (n - 1) // 2
        )


def test_linear_search_best_case_is_one_comparison():
    assert linear_search_comparisons([7, 8, 9], 7) == 1


def test_binary_search_comparisons_grow_like_log():
    assert (
        binary_search_comparisons(list(range(1_000_000)), -1)
        <= 20
    )
    assert binary_search_comparisons([1, 2, 3], 2) == 1


@pytest.mark.parametrize(
    ("n", "steps"),
    [(1, 0), (2, 1), (8, 3), (12, 3), (1_000_000, 19)],
)
def test_halving_steps(n, steps):
    assert halving_steps(n) == steps


def test_growth_row():
    row = growth_row(16)
    assert row["log n"] == 4
    assert row["n log n"] == 64
    assert row["2^n"] == 65536
    assert list(GROWTH_FUNCTIONS) == [
        "1",
        "log n",
        "n",
        "n log n",
        "n^2",
        "n^3",
        "2^n",
    ]


def test_time_it_returns_a_positive_time():
    assert time_it(lambda: sum(range(1000))) > 0


def test_doubling_ratios_has_one_ratio_per_round():
    ratios = doubling_ratios(sorted, 1000, 3)
    assert len(ratios) == 3
    assert all(r > 0 for r in ratios)


def test_time_it_rejects_zero_repeats():
    with pytest.raises(ValueError):
        time_it(lambda: None, repeat=0)
