"""Every snippet of chapter 11 that prints something."""

from dsa.chapter11.elementary import (
    insertion_sort,
    selection_sort,
    sinking_passes,
)
from dsa.chapter11.measure import compare_sorts

for row in sinking_passes([5, 1, 4, 2, 3]):
    print(row)
# [1, 4, 2, 3, 5]
# [1, 2, 3, 4, 5]
# [1, 2, 3, 4, 5]
# [1, 2, 3, 4, 5]

grades = [70, 95, 60, 85]
stats = selection_sort(grades)
print(grades, stats.comparisons, stats.moves)
# [60, 70, 85, 95] 6 3

almost = [1, 2, 4, 3, 5, 6]
print(insertion_sort(almost).comparisons)
# 6

reversed_data = list(range(100, 0, -1))
for m in compare_sorts(reversed_data):
    print(f"{m.name:20}{m.comparisons:6}{m.moves:6}")
sorted_data = list(range(1, 101))
for m in compare_sorts(sorted_data):
    print(f"{m.name:20}{m.comparisons:6}{m.moves:6}")
