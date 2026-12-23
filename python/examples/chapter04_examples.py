"""Usage snippets that appear in chapter 4 of the book."""

from dsa.chapter04.backtracking import (
    knapsack,
    min_coins,
    n_queens,
)
from dsa.chapter04.greedy import (
    COLONES,
    Item,
    Meeting,
    fractional_knapsack,
    greedy_change,
    greedy_knapsack_01,
    select_meetings,
)

print(greedy_change(1385, COLONES))
# [500, 500, 100, 100, 100, 50, 25, 10]
print(greedy_change(6, [4, 3, 1]))
# [4, 1, 1]
print(min_coins(6, [4, 3, 1]))
# [3, 3]

meetings = [
    Meeting("design", 9, 12),
    Meeting("standup", 9, 10),
    Meeting("review", 10, 11),
    Meeting("lunch", 11, 13),
    Meeting("demo", 12, 14),
]
print([m.name for m in select_meetings(meetings)])
# ['standup', 'review', 'lunch']

tools = [
    Item("drill", 8, 56),
    Item("saw", 15, 90),
    Item("toolbox", 25, 125),
]
print(fractional_knapsack(tools, 40))
# 231.0
print([i.name for i in greedy_knapsack_01(tools, 40)])
# ['drill', 'saw']
value, chosen = knapsack(tools, 40)
print(value, [i.name for i in chosen])
# 215.0 ['saw', 'toolbox']

print(n_queens(8))
# [0, 4, 7, 5, 2, 6, 1, 3]
