"""Section 5.6: when the subproblems repeat."""


def fibonacci_memo(
    n: int, memo: dict[int, int] | None = None
) -> int:
    """Fibonacci that remembers every answer it has already
    computed.
    """
    if memo is None:
        memo = {}
    if n < 2:
        return n
    if n not in memo:
        memo[n] = fibonacci_memo(n - 1, memo) + fibonacci_memo(
            n - 2, memo
        )
    return memo[n]


def repeated_subproblems(n: int) -> dict[int, int]:
    """How many times the plain recursive Fibonacci is called
    with each argument.
    """
    counts: dict[int, int] = {}

    def fib(k: int) -> int:
        counts[k] = counts.get(k, 0) + 1
        return k if k < 2 else fib(k - 1) + fib(k - 2)

    fib(n)
    return counts
