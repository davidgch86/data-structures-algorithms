"""Chapter 3 challenges."""


def divide_by_subtraction(dividend: int, divisor: int) -> int:
    """Integer division of non-negative numbers using only
    subtraction.
    """
    if divisor == 0:
        raise ZeroDivisionError("cannot divide by zero")
    if dividend < 0 or divisor < 0:
        raise ValueError("use non-negative numbers")
    if dividend < divisor:
        return 0
    return 1 + divide_by_subtraction(
        dividend - divisor, divisor
    )


def sort_descending(values: list[int]) -> list[int]:
    if len(values) <= 1:
        return list(values)
    largest = max(values)
    rest = list(values)
    rest.remove(largest)
    return [largest] + sort_descending(rest)


def permutations(text: str) -> list[str]:
    if len(text) <= 1:
        return [text]
    result: list[str] = []
    for i, letter in enumerate(text):
        for rest in permutations(text[:i] + text[i + 1 :]):
            result.append(letter + rest)
    return result
