"""Section 5.2: recursive binary search."""


def first_occurrence(
    values: list[int],
    target: int,
    low: int = 0,
    high: int | None = None,
) -> int:
    """Index of the FIRST copy of target in a sorted list with
    repeats, or -1.
    """
    if high is None:
        high = len(values)
    if low >= high:
        return -1
    middle = (low + high) // 2
    if values[middle] < target:
        return first_occurrence(
            values, target, middle + 1, high
        )
    if values[middle] > target:
        return first_occurrence(values, target, low, middle)
    # maybe there is one before
    earlier = first_occurrence(values, target, low, middle)
    return earlier if earlier != -1 else middle


def integer_sqrt(n: int) -> int:
    """Largest whole number r with r * r <= n, found with binary
    search.
    """
    if n < 0:
        raise ValueError(
            "integer_sqrt() needs a non-negative number"
        )

    def search(low: int, high: int) -> int:
        if low == high:
            return low
        middle = (low + high + 1) // 2
        if middle * middle <= n:
            return search(middle, high)
        return search(low, middle - 1)

    return search(0, n)
