"""Section 11.6: sorting in your language."""

from dataclasses import dataclass


@dataclass(frozen=True)
class Student:
    name: str
    grade: int


def by_grade_then_name(
    students: list[Student],
) -> list[Student]:
    """Highest grade first; ties in alphabetical order."""
    return sorted(students, key=lambda s: (-s.grade, s.name))


def by_grade_keeping_order(
    students: list[Student],
) -> list[Student]:
    """Highest grade first; ties keep the order they had,
    because sorted() is stable.
    """
    return sorted(students, key=lambda s: s.grade, reverse=True)
