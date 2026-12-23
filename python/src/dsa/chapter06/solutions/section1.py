"""Section 6.1: memoization."""


def climb_stairs(
    n: int, memo: dict[int, int] | None = None
) -> int:
    """Ways to climb n steps taking 1 or 2 steps at a time."""
    if n < 0:
        raise ValueError("n cannot be negative")
    if memo is None:
        memo = {}
    if n <= 1:
        return 1
    if n not in memo:
        memo[n] = climb_stairs(n - 1, memo) + climb_stairs(
            n - 2, memo
        )
    return memo[n]


def tribonacci(
    n: int, memo: dict[int, int] | None = None
) -> int:
    """0, 0, 1, 1, 2, 4, 7, 13, ...: each value is the sum of
    the three before it.
    """
    if memo is None:
        memo = {}
    if n < 2:
        return 0
    if n == 2:
        return 1
    if n not in memo:
        memo[n] = (
            tribonacci(n - 1, memo)
            + tribonacci(n - 2, memo)
            + tribonacci(n - 3, memo)
        )
    return memo[n]
