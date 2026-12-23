"""Values, decisions, loops and functions (section 1.3)."""


def average(values: list[float]) -> float:
    """Return the arithmetic mean of a non-empty list."""
    if not values:
        raise ValueError("values must not be empty")
    return sum(values) / len(values)


def grade_label(score: int) -> str:
    if score >= 90:
        return "excellent"
    elif score >= 70:
        return "pass"
    else:
        return "fail"


def count_even(numbers: list[int]) -> int:
    count = 0
    for n in numbers:
        if n % 2 == 0:
            count += 1
    return count


def countdown(start: int) -> list[int]:
    result: list[int] = []
    while start > 0:
        result.append(start)
        start -= 1
    return result
