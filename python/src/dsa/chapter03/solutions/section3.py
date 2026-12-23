"""Section 3.3: thinking recursively."""


def reverse_string(text: str) -> str:
    if len(text) <= 1:
        return text
    return reverse_string(text[1:]) + text[0]


def count_occurrences[T](items: list[T], target: T) -> int:
    if not items:
        return 0
    first = 1 if items[0] == target else 0
    return first + count_occurrences(items[1:], target)


def gcd(a: int, b: int) -> int:
    if b == 0:
        return abs(a)
    return gcd(b, a % b)
