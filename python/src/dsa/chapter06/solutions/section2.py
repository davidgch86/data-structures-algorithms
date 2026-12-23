"""Section 6.2: tabulation."""


def climb_stairs_table(n: int) -> int:
    ways = [1] * (n + 1)
    for i in range(2, n + 1):
        ways[i] = ways[i - 1] + ways[i - 2]
    return ways[n]


def max_non_adjacent_sum(values: list[int]) -> int:
    """Largest sum of values with no two neighbors taken (all
    values non-negative).
    """
    # best sums that take / skip the previous value
    take, skip = 0, 0
    for value in values:
        take, skip = skip + value, max(take, skip)
    return max(take, skip)
