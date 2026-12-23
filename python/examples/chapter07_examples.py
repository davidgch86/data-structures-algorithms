"""Every snippet of chapter 7 that prints something."""

import math
import random

from dsa.chapter07.probabilistic import (
    estimate_pi,
    is_probably_prime,
    is_valid_queens,
    quickselect,
    solve_queens,
)

# a fixed seed: the same run every time
rng = random.Random(2026)

estimate = estimate_pi(1_000_000, rng)
print(abs(estimate - math.pi) < 0.01)
# True: about 3.14

print(is_probably_prime(2_147_483_647, 20, rng))
# True: 2**31 - 1 is prime
print(is_probably_prime(561, 20, rng))
# False: 561 = 3 * 11 * 17

solution, attempts = solve_queens(8, rng)
print(is_valid_queens(solution))
# True

ages = [34, 19, 52, 27, 41, 23, 38]
print(quickselect(ages, len(ages) // 2, rng))
# 34, the median
