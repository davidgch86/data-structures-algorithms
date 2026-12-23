import math
import random

import pytest

from dsa.chapter05.divide_conquer import hanoi
from dsa.chapter05.solutions.challenges import (
    count_inversions,
    kadane,
    karatsuba,
)
from dsa.chapter05.solutions.section1 import min_max, sum_halves
from dsa.chapter05.solutions.section2 import (
    first_occurrence,
    integer_sqrt,
)
from dsa.chapter05.solutions.section3 import (
    multiplications,
    power_mod,
)
from dsa.chapter05.solutions.section4 import (
    hanoi_count,
    is_valid_solution,
)
from dsa.chapter05.solutions.section5 import (
    merge_sort_by,
    merge_three,
)
from dsa.chapter05.solutions.section6 import (
    fibonacci_memo,
    repeated_subproblems,
)
from dsa.chapter05.solutions.section8 import max_subarray_range


def test_min_max_and_sum_halves():
    assert min_max([4, -1, 9, 3]) == (-1, 9)
    assert min_max([7]) == (7, 7)
    with pytest.raises(ValueError):
        min_max([])
    assert sum_halves([]) == 0
    assert sum_halves(list(range(101))) == 5050


def test_first_occurrence():
    values = [1, 2, 2, 2, 3, 5, 5, 8]
    assert first_occurrence(values, 2) == 1
    assert first_occurrence(values, 5) == 5
    assert first_occurrence(values, 8) == 7
    assert first_occurrence(values, 4) == -1
    assert first_occurrence([7] * 50, 7) == 0


@pytest.mark.parametrize(
    "n", [*range(0, 200), 10**12, 10**12 - 1]
)
def test_integer_sqrt(n):
    assert integer_sqrt(n) == math.isqrt(n)


def test_integer_sqrt_rejects_negatives():
    with pytest.raises(ValueError):
        integer_sqrt(-1)


def test_power_mod_and_multiplications():
    assert power_mod(3, 200, 1000) == pow(3, 200, 1000)
    assert power_mod(5, 0, 1) == 0
    assert power_mod(2, 10, 1025) == 1024
    assert multiplications(1) == 2
    assert multiplications(1024) == 12
    assert multiplications(1_000_000) < 40


def test_hanoi_count_and_validation():
    assert [hanoi_count(n) for n in range(6)] == [
        0,
        1,
        3,
        7,
        15,
        31,
    ]
    assert is_valid_solution(3, hanoi(3, "A", "C", "B"))
    assert not is_valid_solution(2, [("A", "C"), ("A", "C")])
    assert not is_valid_solution(1, [("B", "C")])
    assert not is_valid_solution(2, [("A", "B"), ("A", "C")])


def test_merge_sort_by_is_stable():
    words = ["pear", "fig", "apple", "kiwi", "plum", "date"]
    assert merge_sort_by(words, len) == [
        "fig",
        "pear",
        "kiwi",
        "plum",
        "date",
        "apple",
    ]
    assert merge_three([1, 7], [2, 8], [0, 9]) == [
        0,
        1,
        2,
        7,
        8,
        9,
    ]


def test_fibonacci_memo_and_repeats():
    assert fibonacci_memo(90) == 2880067194370816120
    counts = repeated_subproblems(10)
    assert counts[10] == 1
    assert counts[9] == 1
    assert counts[2] == 34
    assert counts[1] == 55


def test_max_subarray_range():
    sales = [3, -5, 6, -2, 4, 1, -7, 2, -1]
    assert max_subarray_range(sales) == (2, 6, 9)
    with pytest.raises(ValueError):
        max_subarray_range([])


@pytest.mark.parametrize("seed", range(30))
def test_max_subarray_range_total_matches_slice(seed):
    rng = random.Random(seed)
    values = [
        rng.randint(-20, 20) for _ in range(rng.randint(1, 25))
    ]
    start, end, total = max_subarray_range(values)
    assert sum(values[start:end]) == total == kadane(values)


@pytest.mark.parametrize("seed", range(20))
def test_karatsuba(seed):
    rng = random.Random(seed)
    x, y = rng.randint(0, 10**30), rng.randint(0, 10**25)
    assert karatsuba(x, y) == x * y


@pytest.mark.parametrize("seed", range(20))
def test_count_inversions(seed):
    rng = random.Random(seed)
    values = [
        rng.randint(0, 30) for _ in range(rng.randint(0, 40))
    ]
    brute = sum(
        1
        for i in range(len(values))
        for j in range(i + 1, len(values))
        if values[i] > values[j]
    )
    assert count_inversions(values) == brute
