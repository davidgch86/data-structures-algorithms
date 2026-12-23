"""Section 1.8 exercise solution: tests written for
is_leap_year.
"""

import pytest

from dsa.chapter01.solutions.section3 import is_leap_year


def test_year_divisible_by_4_is_leap():
    assert is_leap_year(2024)


def test_year_divisible_by_100_is_not_leap():
    assert not is_leap_year(1900)


def test_year_divisible_by_400_is_leap():
    assert is_leap_year(2000)


@pytest.mark.parametrize("year", [2023, 2025, 2026])
def test_ordinary_years_are_not_leap(year):
    assert not is_leap_year(year)
