"""Divide and conquer: split the problem, solve the halves,
combine the answers.
"""


def max_value(
    values: list[int], low: int = 0, high: int | None = None
) -> int:
    """Largest value in values[low:high], found by halves."""
    if high is None:
        high = len(values)
    if low >= high:
        raise ValueError("max_value() needs at least one value")
    # base case: one value
    if high - low == 1:
        return values[low]
    middle = (low + high) // 2  # divide
    left = max_value(values, low, middle)  # conquer
    right = max_value(values, middle, high)  # conquer
    return max(left, right)  # combine


def binary_search(
    values: list[int],
    target: int,
    low: int = 0,
    high: int | None = None,
) -> int:
    """Index of target in the sorted list, or -1 if it is not
    there.
    """
    if high is None:
        high = len(values)
    if low >= high:
        # empty range: not found
        return -1
    middle = (low + high) // 2
    if values[middle] == target:
        return middle
    if values[middle] < target:
        return binary_search(values, target, middle + 1, high)
    return binary_search(values, target, low, middle)


def fast_power(base: int, exponent: int) -> int:
    """base ** exponent with about log2(exponent)
    multiplications.
    """
    if exponent == 0:
        return 1
    half = fast_power(base, exponent // 2)  # solve ONE half...
    if exponent % 2 == 0:
        return half * half  # ...and reuse it
    return half * half * base


def hanoi(
    n: int, source: str, target: str, spare: str
) -> list[tuple[str, str]]:
    """The moves that take n disks from source to target."""
    if n == 0:
        return []
    return (
        # move n - 1 disks out of the way
        hanoi(n - 1, source, spare, target)
        # move the largest disk
        + [(source, target)]
        # put the n - 1 disks back on top
        + hanoi(n - 1, spare, target, source)
    )


def merge(left: list[int], right: list[int]) -> list[int]:
    """Combine two sorted lists into one sorted list."""
    result: list[int] = []
    i = j = 0
    while i < len(left) and j < len(right):
        if left[i] <= right[j]:
            result.append(left[i])
            i += 1
        else:
            result.append(right[j])
            j += 1
    # one of these two is empty
    result.extend(left[i:])
    result.extend(right[j:])
    return result


def merge_sort(values: list[int]) -> list[int]:
    if len(values) <= 1:
        return list(values)
    middle = len(values) // 2
    left = merge_sort(values[:middle])
    right = merge_sort(values[middle:])
    return merge(left, right)


def max_crossing_sum(
    values: list[int], low: int, middle: int, high: int
) -> int:
    """Best sum of a run that crosses the middle: it ends at
    middle - 1 and starts at middle.
    """
    best_left = current = values[middle - 1]
    for i in range(middle - 2, low - 1, -1):
        current += values[i]
        best_left = max(best_left, current)
    best_right = current = values[middle]
    for i in range(middle + 1, high):
        current += values[i]
        best_right = max(best_right, current)
    return best_left + best_right


def max_subarray(
    values: list[int], low: int = 0, high: int | None = None
) -> int:
    """Largest sum of a non-empty run of consecutive values."""
    if high is None:
        high = len(values)
    if low >= high:
        raise ValueError(
            "max_subarray() needs at least one value"
        )
    if high - low == 1:
        return values[low]
    middle = (low + high) // 2
    return max(
        # entirely on the left
        max_subarray(values, low, middle),
        # entirely on the right
        max_subarray(values, middle, high),
        # across the middle
        max_crossing_sum(values, low, middle, high),
    )
