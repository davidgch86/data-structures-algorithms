import math

import pytest

from dsa.chapter02.algorithms import (
    has_duplicates,
    linear_search,
)
from dsa.chapter02.solutions.challenges import (
    crossover,
    timing_table,
)
from dsa.chapter02.solutions.section1 import (
    find_min_max,
    second_largest,
)
from dsa.chapter02.solutions.section2 import (
    measure_linear_search,
)
from dsa.chapter02.solutions.section3 import (
    count_pair_checks,
    digit_loop_steps,
    pair_checks_formula,
)
from dsa.chapter02.solutions.section5 import find_n0
from dsa.chapter02.solutions.section6 import (
    all_subsets,
    doubling_steps,
)
from dsa.chapter02.solutions.section8 import (
    common_elements,
    common_elements_slow,
    has_pair_with_sum,
)
from dsa.chapter02.solutions.section9 import (
    compare_duplicate_checks,
)


def test_find_min_max():
    assert find_min_max([3, 9, 2, 7]) == (2, 9)
    assert find_min_max([5]) == (5, 5)
    with pytest.raises(ValueError):
        find_min_max([])


def test_second_largest():
    assert second_largest([3, 9, 2, 7]) == 7
    assert second_largest([9, 9, 4]) == 4
    with pytest.raises(ValueError):
        second_largest([5, 5])


def test_measure_linear_search():
    results = measure_linear_search([100, 1000])
    assert [n for n, _ in results] == [100, 1000]
    assert all(seconds > 0 for _, seconds in results)


@pytest.mark.parametrize("n", [0, 1, 2, 10, 57])
def test_pair_checks(n):
    assert count_pair_checks(n) == pair_checks_formula(n)


@pytest.mark.parametrize(
    ("n", "steps"),
    [(0, 0), (7, 1), (10, 2), (4096, 4), (1_000_000, 7)],
)
def test_digit_loop_steps(n, steps):
    assert digit_loop_steps(n) == steps


def test_find_n0_for_the_book_example():
    assert find_n0(lambda n: 3 * n + 2, lambda n: n, 5) == 1
    assert find_n0(lambda n: 3 * n + 2, lambda n: n, 4) == 2
    assert (
        find_n0(lambda n: n * n, lambda n: n, 100, limit=1000)
        is None
    )


def test_doubling_steps():
    assert doubling_steps(1) == 0
    assert doubling_steps(1_000_000) == 20
    assert doubling_steps(1_000_000) == math.ceil(
        math.log2(1_000_000)
    )


def test_all_subsets():
    subsets = all_subsets(["a", "b", "c"])
    assert len(subsets) == 8
    assert sorted(map(tuple, subsets)) == sorted(
        [
            (),
            ("a",),
            ("b",),
            ("c",),
            ("a", "b"),
            ("a", "c"),
            ("b", "c"),
            ("a", "b", "c"),
        ]
    )


def test_common_elements_versions_agree():
    a, b = [5, 1, 9, 3], [3, 4, 5]
    assert (
        common_elements(a, b)
        == common_elements_slow(a, b)
        == [5, 3]
    )


def test_has_pair_with_sum():
    assert has_pair_with_sum([1, 3, 4, 6, 9], 10)
    assert not has_pair_with_sum([1, 3, 4, 6, 9], 2)
    assert not has_pair_with_sum([], 0)


def test_compare_duplicate_checks_shape():
    ratios = compare_duplicate_checks(start=100, rounds=2)
    assert set(ratios) == {
        "has_duplicates",
        "has_duplicates_fast",
    }
    assert all(len(r) == 2 for r in ratios.values())


def test_timing_table():
    algorithms = {
        "search": lambda d: linear_search(d, -1),
        "dups": has_duplicates,
    }
    rows = timing_table(algorithms, [50, 100])
    assert [row["n"] for row in rows] == [50, 100]
    assert set(rows[0]) == {"n", "search", "dups"}


def test_crossover():
    assert crossover(lambda n: n * n, lambda n: 100 * n) == 101
    assert (
        crossover(lambda n: 2**n, lambda n: n**3, limit=100)
        == 10
    )
