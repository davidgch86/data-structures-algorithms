"""Section 5.1: the three steps of divide and conquer."""


def min_max(
    values: list[int], low: int = 0, high: int | None = None
) -> tuple[int, int]:
    """Smallest and largest value, found by halves."""
    if high is None:
        high = len(values)
    if not values:
        raise ValueError("min_max() needs at least one value")
    if high - low == 1:
        return values[low], values[low]
    middle = (low + high) // 2
    left_min, left_max = min_max(values, low, middle)
    right_min, right_max = min_max(values, middle, high)
    return min(left_min, right_min), max(left_max, right_max)


def sum_halves(values: list[int]) -> int:
    """Sum of the values, splitting the list in two halves."""
    if not values:
        return 0
    if len(values) == 1:
        return values[0]
    middle = len(values) // 2
    return sum_halves(values[:middle]) + sum_halves(
        values[middle:]
    )
