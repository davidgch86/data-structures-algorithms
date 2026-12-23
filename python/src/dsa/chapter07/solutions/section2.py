"""Section 7.2: numerical algorithms."""

import math
import random
from collections.abc import Callable

from dsa.chapter07.probabilistic import estimate_pi


def estimate_integral(
    f: Callable[[float], float],
    a: float,
    b: float,
    samples: int,
    rng: random.Random,
) -> float:
    """Average of f at random points, times the width: an
    estimate of the area under f.
    """
    total = sum(f(rng.uniform(a, b)) for _ in range(samples))
    return (b - a) * total / samples


def pi_errors(
    sizes: list[int], rng: random.Random
) -> list[float]:
    """Absolute error of estimate_pi for each number of
    samples."""
    return [
        abs(estimate_pi(size, rng) - math.pi) for size in sizes
    ]
