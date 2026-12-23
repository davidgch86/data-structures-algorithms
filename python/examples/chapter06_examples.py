"""Every snippet of chapter 6 that prints something."""

from dsa.chapter04.greedy import Item
from dsa.chapter06.dynamic import (
    fibonacci_memo,
    fibonacci_table,
    fibonacci_two_values,
    grid_paths,
    knapsack,
    lcs,
    longest_snake,
    min_coins,
)

print(fibonacci_memo(90))
# 2880067194370816120
print(fibonacci_table(10), fibonacci_two_values(10))
# 55 55

print(min_coins(6, [4, 3, 1]))
# 2
print(min_coins(1385, [500, 100, 50, 25, 10, 5]))
# 8
print(min_coins(7, [2, 4]))
# None

print(grid_paths(3, 3))
# 6
print(grid_paths(10, 10))
# 48620

tools = [
    Item("drill", 8, 56),
    Item("saw", 15, 90),
    Item("toolbox", 25, 125),
]
value, chosen = knapsack(tools, 40)
print(value, [i.name for i in chosen])
# 215.0 ['saw', 'toolbox']

print(lcs("GATTACA", "TACCAGA"))
# TACA

grid = [
    [4, 5, 6, 1, 3],
    [9, 2, 7, 8, 0],
    [3, 6, 4, 7, 6],
    [1, 8, 2, 9, 5],
]
print(longest_snake(grid))
# [4, 5, 6, 7, 8, 7, 6, 5]
