"""Every snippet of chapter 12 that prints something."""

import random

from dsa.chapter12.efficient import merge_sort, quicksort
from dsa.chapter12.heap import BinaryHeap, HeapJobQueue
from dsa.chapter12.measure import compare_sorts
from dsa.chapter12.radix import radix_sort

scores = [45, 12, 30, 8, 51, 27, 19]
print(merge_sort(scores).comparisons, scores)
# 14 [8, 12, 19, 27, 30, 45, 51]

ages = [31, 18, 25, 40, 22]
quicksort(ages)
print(ages)
# [18, 22, 25, 31, 40]

heap: BinaryHeap[int] = BinaryHeap()
for n in [5, 3, 8, 1]:
    heap.push(n)
print([heap.pop() for _ in range(4)])
# [1, 3, 5, 8]

jobs = HeapJobQueue()
for name, priority in [
    ("T1", 3),
    ("T2", 100),
    ("T3", 99),
    ("T4", 3),
    ("T5", 1000),
]:
    jobs.enqueue(name, priority)
print([jobs.dequeue() for _ in range(5)])
# ['T5', 'T2', 'T3', 'T1', 'T4']

codes = [170, 45, 75, 90, 802, 24, 2, 66]
print(radix_sort(codes), codes)
# 3 [2, 24, 45, 66, 75, 90, 170, 802]

data = list(range(1, 5_001))
random.Random(2026).shuffle(data)
for m in compare_sorts(data):
    print(f"{m.name:10}{m.comparisons:12,}{m.seconds:10.3f} s")
