"""The recursive functions explained in chapter 3."""


def factorial_iterative(n: int) -> int:
    if n < 0:
        raise ValueError("there is no factorial of a negative")
    result = 1
    for i in range(2, n + 1):
        result *= i
    return result


def factorial(n: int) -> int:
    if n < 0:
        raise ValueError("there is no factorial of a negative")
    if n <= 1:  # base case: 0! = 1! = 1
        return 1
    # recursive case: a smaller problem
    return n * factorial(n - 1)


def factorial_trace(
    n: int, depth: int = 0
) -> tuple[int, list[str]]:
    """n! and its calls and returns, indented by depth."""
    if n < 0:
        raise ValueError("there is no factorial of a negative")
    indent = "  " * depth
    if n <= 1:
        return 1, [f"{indent}factorial({n}) returns 1"]
    below, inner = factorial_trace(n - 1, depth + 1)
    result = n * below
    return result, [
        f"{indent}factorial({n}) calls factorial({n - 1})",
        *inner,
        f"{indent}factorial({n}) returns {result}",
    ]


def sum_array(values: list[int], size: int) -> int:
    if size == 0:
        return 0
    return sum_array(values, size - 1) + values[size - 1]


def is_palindrome(text: str) -> bool:
    if len(text) <= 1:
        return True
    if text[0].lower() != text[-1].lower():
        return False
    return is_palindrome(text[1:-1])


def sum_digits_in_text(text: str) -> int:
    if not text:
        return 0
    first = int(text[0]) if text[0].isdecimal() else 0
    return first + sum_digits_in_text(text[1:])


def reverse_number(n: int) -> int:
    return _reverse(n, 0)


def _reverse(n: int, reversed_so_far: int) -> int:
    if n == 0:
        return reversed_so_far
    return _reverse(n // 10, reversed_so_far * 10 + n % 10)


def is_even(n: int) -> bool:
    if n == 0:
        return True
    return is_odd(n - 1)


def is_odd(n: int) -> bool:
    if n == 0:
        return False
    return is_even(n - 1)


def fibonacci(n: int) -> int:
    if n < 2:
        return n
    return fibonacci(n - 1) + fibonacci(n - 2)


def fibonacci_calls(n: int) -> int:
    """How many calls fibonacci(n) makes, counting the first
    one.
    """
    if n < 2:
        return 1
    return 1 + fibonacci_calls(n - 1) + fibonacci_calls(n - 2)


def russian_multiply(a: int, b: int) -> int:
    if a == 0:
        return 0
    half = russian_multiply(a // 2, b * 2)
    return half + b if a % 2 == 1 else half


def factorial_tail(n: int, accumulator: int = 1) -> int:
    if n < 0:
        raise ValueError("there is no factorial of a negative")
    if n <= 1:
        return accumulator
    return factorial_tail(n - 1, accumulator * n)
