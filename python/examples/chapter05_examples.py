"""Every snippet of chapter 5 that prints something."""

from dsa.chapter03.recursion import fibonacci_calls
from dsa.chapter05.divide_conquer import (
    binary_search,
    fast_power,
    hanoi,
    max_subarray,
    max_value,
    merge,
    merge_sort,
)

print(max_value([3, 8, 1, 9, 4, 7]))
# 9

primes = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29]
print(binary_search(primes, 19))
# 7
print(binary_search(primes, 20))
# -1

print(fast_power(2, 10))
# 1024
print(fast_power(3, 13))
# 1594323

print(hanoi(2, "A", "C", "B"))
# [('A', 'B'), ('A', 'C'), ('B', 'C')]
print(len(hanoi(10, "A", "C", "B")))
# 1023

print(merge([1, 4, 9], [2, 3, 10]))
# [1, 2, 3, 4, 9, 10]
print(merge_sort([45, 12, 30, 8, 51, 27, 19]))
# [8, 12, 19, 27, 30, 45, 51]

print(fibonacci_calls(30))
# 2692537

sales = [3, -5, 6, -2, 4, 1, -7, 2, -1]
print(max_subarray(sales))
# 9
