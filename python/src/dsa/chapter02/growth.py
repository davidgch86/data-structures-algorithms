"""The most common growth functions, to compare how fast they
grow.
"""

import math
from collections.abc import Callable

GROWTH_FUNCTIONS: dict[str, Callable[[int], float]] = {
    "1": lambda n: 1,
    "log n": lambda n: math.log2(n),
    "n": lambda n: n,
    "n log n": lambda n: n * math.log2(n),
    "n^2": lambda n: n**2,
    "n^3": lambda n: n**3,
    "2^n": lambda n: 2**n,
}


def growth_row(n: int) -> dict[str, float]:
    return {name: f(n) for name, f in GROWTH_FUNCTIONS.items()}
