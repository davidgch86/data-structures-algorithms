import pytest

from dsa.chapter03.recursion import (
    factorial,
    factorial_iterative,
    factorial_tail,
    factorial_trace,
    fibonacci,
    fibonacci_calls,
    is_even,
    is_odd,
    is_palindrome,
    reverse_number,
    russian_multiply,
    sum_array,
    sum_digits_in_text,
)


@pytest.mark.parametrize(
    ("n", "expected"), [(0, 1), (1, 1), (4, 24), (10, 3628800)]
)
def test_factorial_versions_agree(n, expected):
    assert (
        factorial(n)
        == factorial_iterative(n)
        == factorial_tail(n)
        == expected
    )


def test_sum_array_uses_only_the_first_size_elements():
    assert sum_array([1, 2, 6], 3) == 9
    assert sum_array([1, 2, 6], 2) == 3
    assert sum_array([], 0) == 0


@pytest.mark.parametrize(
    "word", ["Ana", "oso", "somarramos", "sometemos", "a", ""]
)
def test_palindromes(word):
    assert is_palindrome(word)


@pytest.mark.parametrize("word", ["casa", "ab", "Anita"])
def test_not_palindromes(word):
    assert not is_palindrome(word)


def test_sum_digits_in_text():
    assert (
        sum_digits_in_text("Buenas1Noches4@^&*(7@#$#$@#$8$%@#%")
        == 20
    )
    assert sum_digits_in_text("no digits") == 0


@pytest.mark.parametrize(
    ("n", "expected"),
    [(1234, 4321), (7, 7), (1200, 21), (0, 0)],
)
def test_reverse_number(n, expected):
    assert reverse_number(n) == expected


@pytest.mark.parametrize("n", range(10))
def test_even_and_odd(n):
    assert is_even(n) == (n % 2 == 0)
    assert is_odd(n) == (n % 2 == 1)


def test_fibonacci_and_its_calls():
    assert [fibonacci(n) for n in range(10)] == [
        0,
        1,
        1,
        2,
        3,
        5,
        8,
        13,
        21,
        34,
    ]
    for n in range(15):
        assert fibonacci_calls(n) == 2 * fibonacci(n + 1) - 1


@pytest.mark.parametrize(
    ("a", "b"), [(13, 21), (0, 5), (1, 9), (100, 37)]
)
def test_russian_multiply(a, b):
    assert russian_multiply(a, b) == a * b


def test_sum_digits_ignores_symbols_like_a_superscript():
    assert sum_digits_in_text("m²") == 0
    assert sum_digits_in_text("3 m² + 4") == 7


def test_factorial_rejects_negatives():
    for version in (
        factorial,
        factorial_iterative,
        factorial_tail,
        factorial_trace,
    ):
        with pytest.raises(ValueError):
            version(-1)


def test_factorial_trace_returns_the_result_too():
    result, lines = factorial_trace(3)
    assert result == 6
    assert lines[-1] == "factorial(3) returns 6"
