"""Section 2.5: big O notation."""

from collections.abc import Callable


def find_n0(
    f: Callable[[int], float],
    g: Callable[[int], float],
    c: float,
    limit: int = 10_000,
) -> int | None:
    """Smallest n0 such that f(n) <= c * g(n) for every n from
    n0 up to limit.
    """
    n0: int | None = None
    for n in range(1, limit + 1):
        if f(n) <= c * g(n):
            if n0 is None:
                n0 = n
        else:
            n0 = None
    return n0
