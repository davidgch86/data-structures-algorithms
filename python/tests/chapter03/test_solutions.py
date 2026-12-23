import sys

import pytest

from dsa.chapter03.solutions.challenges import (
    divide_by_subtraction,
    permutations,
    sort_descending,
)
from dsa.chapter03.solutions.section1 import (
    count_digits,
    power,
    sum_to,
)
from dsa.chapter03.solutions.section2 import (
    max_depth_reached,
    sum_to_trace,
)
from dsa.chapter03.solutions.section3 import (
    count_occurrences,
    gcd,
    reverse_string,
)
from dsa.chapter03.solutions.section4 import (
    binary_strings,
    count_paths,
)
from dsa.chapter03.solutions.section6 import (
    russian_multiply_iterative,
    sum_list_loop,
    sum_list_tail,
)


def test_section2():
    assert sum_to(100) == 5050
    assert [
        count_digits(n) for n in (0, 7, 42, -305, 1_000_000)
    ] == [1, 1, 2, 3, 7]
    assert power(2, 10) == 1024
    assert power(5, 0) == 1
    with pytest.raises(ValueError):
        power(2, -1)


def test_sum_to_trace():
    assert sum_to_trace(2) == (
        3,
        [
            "sum_to(2) calls sum_to(1)",
            "  sum_to(1) calls sum_to(0)",
            "    sum_to(0) returns 0",
            "  sum_to(1) returns 1",
            "sum_to(2) returns 3",
        ],
    )


def test_max_depth_reached():
    assert max_depth_reached(100) == 100
    assert (
        max_depth_reached(10 * sys.getrecursionlimit())
        < 10 * sys.getrecursionlimit()
    )


def test_section4():
    assert reverse_string("recursion") == "noisrucer"
    assert reverse_string("") == ""
    assert count_occurrences([1, 2, 1, 3, 1], 1) == 3
    assert count_occurrences([], "a") == 0
    assert gcd(48, 18) == 6
    assert gcd(7, 0) == 7


def test_section5():
    assert binary_strings(2) == ["00", "10", "01", "11"]
    assert len(binary_strings(10)) == 1024
    assert count_paths(3, 3) == 6
    assert count_paths(1, 5) == 1


def test_section7():
    values = [4, 8, 15, 16, 23, 42]
    assert sum_list_tail(values) == sum_list_loop(values) == 108
    assert russian_multiply_iterative(13, 21) == 273


def test_divide_by_subtraction():
    assert divide_by_subtraction(17, 5) == 3
    assert divide_by_subtraction(4, 9) == 0
    with pytest.raises(ZeroDivisionError):
        divide_by_subtraction(5, 0)
    with pytest.raises(ValueError):
        divide_by_subtraction(-5, 2)


def test_sort_descending():
    assert sort_descending([3, 9, 1, 9, 4]) == [9, 9, 4, 3, 1]
    assert sort_descending([]) == []


def test_permutations():
    assert sorted(permutations("abc")) == [
        "abc",
        "acb",
        "bac",
        "bca",
        "cab",
        "cba",
    ]
    assert len(permutations("abcde")) == 120


def test_russian_multiply_iterative_rejects_negative():
    with pytest.raises(ValueError):
        russian_multiply_iterative(-3, 5)
