"""Section 2.1: what an algorithm is."""


def find_min_max(values: list[int]) -> tuple[int, int]:
    if not values:
        raise ValueError("values must not be empty")
    smallest = largest = values[0]
    for value in values[1:]:
        if value < smallest:
            smallest = value
        elif value > largest:
            largest = value
    return smallest, largest


def second_largest(values: list[int]) -> int:
    first: int | None = None
    second: int | None = None
    for value in values:
        if first is None or value > first:
            first, second = value, first
        elif value != first and (
            second is None or value > second
        ):
            second = value
    if second is None:
        raise ValueError("need at least two different values")
    return second
