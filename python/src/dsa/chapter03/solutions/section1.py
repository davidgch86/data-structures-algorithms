"""Section 3.1: your first recursive functions."""


def sum_to(n: int) -> int:
    if n == 0:
        return 0
    return n + sum_to(n - 1)


def count_digits(n: int) -> int:
    n = abs(n)
    if n < 10:
        return 1
    return 1 + count_digits(n // 10)


def power(base: float, exponent: int) -> float:
    if exponent < 0:
        raise ValueError("exponent must not be negative")
    if exponent == 0:
        return 1
    return base * power(base, exponent - 1)
