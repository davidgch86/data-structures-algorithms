"""Section 2.9: the doubling test."""

from dsa.chapter02.algorithms import (
    has_duplicates,
    has_duplicates_fast,
)
from dsa.chapter02.timing import doubling_ratios


def compare_duplicate_checks(
    start: int = 500, rounds: int = 4
) -> dict[str, list[float]]:
    return {
        "has_duplicates": doubling_ratios(
            has_duplicates, start, rounds
        ),
        "has_duplicates_fast": doubling_ratios(
            has_duplicates_fast, start * 100, rounds
        ),
    }
