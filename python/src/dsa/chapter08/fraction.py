"""A Fraction ADT: the invariant keeps every fraction in lowest
terms.
"""

from math import gcd


class Fraction:
    __slots__ = ("_denominator", "_numerator")

    def __init__(
        self, numerator: int, denominator: int = 1
    ) -> None:
        if denominator == 0:
            raise ZeroDivisionError(
                "the denominator cannot be zero"
            )
        # keep the sign on top
        if denominator < 0:
            numerator, denominator = -numerator, -denominator
        common = gcd(numerator, denominator)
        # invariant: lowest terms
        self._numerator = numerator // common
        self._denominator = denominator // common

    @property
    def numerator(self) -> int:
        return self._numerator

    @property
    def denominator(self) -> int:
        return self._denominator

    def __add__(self, other: "Fraction") -> "Fraction":
        return Fraction(
            self._numerator * other._denominator
            + other._numerator * self._denominator,
            self._denominator * other._denominator,
        )

    def __mul__(self, other: "Fraction") -> "Fraction":
        return Fraction(
            self._numerator * other._numerator,
            self._denominator * other._denominator,
        )

    def __eq__(self, other: object) -> bool:
        if not isinstance(other, Fraction):
            return NotImplemented
        return (self._numerator, self._denominator) == (
            other._numerator,
            other._denominator,
        )

    def __hash__(self) -> int:
        return hash((self._numerator, self._denominator))

    def __repr__(self) -> str:
        return f"{self._numerator}/{self._denominator}"
