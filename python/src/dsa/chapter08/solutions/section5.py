"""Section 8.5: encapsulation and invariants."""

from dsa.chapter08.fraction import Fraction


def subtract(a: Fraction, b: Fraction) -> Fraction:
    return a + Fraction(-b.numerator, b.denominator)


def divide(a: Fraction, b: Fraction) -> Fraction:
    if b.numerator == 0:
        raise ZeroDivisionError("cannot divide by zero")
    return a * Fraction(b.denominator, b.numerator)


def harmonic(n: int) -> Fraction:
    """1/1 + 1/2 + ... + 1/n, exactly."""
    total = Fraction(0)
    for k in range(1, n + 1):
        total = total + Fraction(1, k)
    return total
