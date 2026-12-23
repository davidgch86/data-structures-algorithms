"""Section 5.8: the maximum subarray."""


def max_subarray_range(
    values: list[int],
) -> tuple[int, int, int]:
    """(start, end, total) of the best run; values[start:end]
    has the largest sum.
    """
    if not values:
        raise ValueError(
            "max_subarray_range() needs at least one value"
        )

    def solve(low: int, high: int) -> tuple[int, int, int]:
        if high - low == 1:
            return low, high, values[low]
        middle = (low + high) // 2
        best = max(
            solve(low, middle),
            solve(middle, high),
            key=lambda r: r[2],
        )
        start, left_total, current = (
            middle - 1,
            values[middle - 1],
            values[middle - 1],
        )
        for i in range(middle - 2, low - 1, -1):
            current += values[i]
            if current > left_total:
                start, left_total = i, current
        end, right_total, current = (
            middle + 1,
            values[middle],
            values[middle],
        )
        for i in range(middle + 1, high):
            current += values[i]
            if current > right_total:
                end, right_total = i + 1, current
        crossing = (start, end, left_total + right_total)
        return max(best, crossing, key=lambda r: r[2])

    return solve(0, len(values))
