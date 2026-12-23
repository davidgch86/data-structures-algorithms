"""Usage snippets that appear in chapter 2 of the book."""

from dsa.chapter02.algorithms import (
    binary_search,
    find_max,
    linear_search,
)
from dsa.chapter02.growth import growth_row
from dsa.chapter02.step_counting import (
    binary_search_comparisons,
    halving_steps,
    has_duplicates_comparisons,
    linear_search_comparisons,
)

print(find_max([3, 9, 2, 7]))
# 9

# 1, 2, ..., 1 000 000
numbers = list(range(1, 1_000_001))
print(linear_search(numbers, 999_999))
# 999998
print(binary_search(numbers, 999_999))
# 999998

# Section 2.3: counting comparisons in the worst case
for n in [10, 100, 1000]:
    data = list(range(n))
    print(
        n,
        linear_search_comparisons(data, -1),
        has_duplicates_comparisons(data),
    )
# 10 10 45
# 100 100 4950
# 1000 1000 499500

# Section 2.6: halving a million
print(halving_steps(1_000_000))
# 19
print(binary_search_comparisons(numbers, -1))
# 19

row = growth_row(1000)
print(round(row["log n"]), row["n"], row["n^2"])
# 10 1000 1000000
