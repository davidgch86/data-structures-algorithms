# Chapter 12: Efficient Sorting and Priority Queues — exercises

Each section of the chapter has its own practice exercises. Try to solve them before you look at the solution.

Solutions:

- Python: [`python/src/dsa/chapter12/solutions/`](../../python/src/dsa/chapter12/solutions/)
- C#: [`csharp/src/Chapter12/Solutions/`](../../csharp/src/Chapter12/Solutions/)

## 12.1 Shell sort: insertion with gaps

1. **Try other gaps.** Write `shell_sort_with_gaps(items, gaps)` / `ShellSortWithGaps(items, gaps)` and `shell_gaps(n)` / `ShellGaps(n)`.

    **`shell_sort_with_gaps` / `ShellSortWithGaps` takes:** a list, which it sorts in place, and any gap sequence that ends in 1. **It returns:** how many comparisons it made.\
    **`shell_gaps` / `ShellGaps` returns:** Shell's original sequence for n elements: n/2, n/4, …, 1, with integer division.\
    **Example:** `shell_gaps(10)` / `ShellGaps(10)` returns \[5, 2, 1\].\
    **To compare:** sort the same random list of 100 elements with Shell's sequence and with the one in this section. Which one compares less?

2. **Is it h-sorted?** A list is **h-sorted** if each element is greater than or equal to the one h positions before it. Write `is_h_sorted(items, h)` / `IsHSorted(items, h)`.

    **Takes:** a list and a gap h.\
    **Returns:** `True` / `true` if it's h-sorted.\
    **Example:** \[1, 0, 2, 1, 3\] is 2-sorted, even though it isn't sorted; \[3, 1, 2\] isn't.

## 12.2 Merge sort: divide, sort, and merge

1. **Merge sort without recursion.** Write `bottom_up_merge_sort(items)` / `BottomUpMergeSort(items)`.

    **Takes:** a list, which it sorts in place.\
    **Rule:** no recursion; merge pieces of size 1, then 2, 4, 8…, until they cover the list.\
    **Example:** \[5, 2, 4, 1, 3\] becomes \[1, 2, 3, 4, 5\].\
    **Hint:** the merge from the section works as is; only who decides which pieces to merge changes.

2. **Stretches that are already sorted.** Write `natural_runs(items)` / `NaturalRuns(items)`. It's the idea Timsort, Python's sort, starts from.

    **Takes:** a list.\
    **Returns:** the list split into its longest sorted stretches, from left to right.\
    **Example:** \[3, 5, 8, 2, 4, 1, 6\] returns \[\[3, 5, 8\], \[2, 4\], \[1, 6\]\].

## 12.3 Quicksort: partitioning around a pivot

1. **Three zones.** With many repeated values, this section's partition goes to waste. Write `three_way_partition(items, pivot)` / `ThreeWayPartition(items, pivot)`, Dijkstra's **Dutch national flag** problem, and use it in `three_way_quicksort(items)` / `ThreeWayQuicksort(items)`.

    **Takes:** a list and a pivot value.\
    **Does:** rearranges the list into three zones: the values smaller than the pivot, the equal ones, and the larger ones.\
    **Returns:** two positions, `lt` and `gt`: where the equal ones start and where the larger ones start.\
    **Example:** with \[3, 1, 3, 5, 3, 2\] and pivot 3 it returns (2, 5): the smaller ones take positions 0 and 1, the three 3s go from 2 to 4, and the 5 ends up at 5.\
    **Think about it:** in three-way quicksort, why doesn't the middle zone get sorted again?

## 12.4 The heap and the priority queue

1. **The k largest.** Write `k_largest(items, k)` / `KLargest(items, k)`.

    **Takes:** a list, maybe a huge one, and a number k.\
    **Returns:** the k largest, from largest to smallest.\
    **Rule:** use a min-heap that never has more than k elements.\
    **Example:** with \[7, 2, 9, 4, 1, 8\] and k = 3 it returns \[9, 8, 7\].\
    **Think about it:** why does it cost O(n log k) and not O(n log n)?

2. **Merge sorted lists.** Several branches send their sales already sorted and you want a single list. Write `merge_k_sorted(lists)` / `MergeKSorted(lists)`.

    **Takes:** several lists, each one sorted.\
    **Returns:** a single sorted list with all the values.\
    **Rule:** the heap can only hold the first pending element of each list.\
    **Example:** with \[1, 4, 9\], \[2, 3\], and \[5\] it returns \[1, 2, 3, 4, 5, 9\].\
    **Hint:** keep in the heap, along with the value, which list it came from and at what position it was.

## 12.5 Heap sort

1. **Is it a heap?** Write `is_max_heap(items)` / `IsMaxHeap(items)`.

    **Takes:** a list that represents a tree as in this section.\
    **Returns:** `True` / `true` if every parent is greater than or equal to its children.\
    **Example:** \[9, 5, 8, 1, 3\] is one; \[5, 9, 8\] isn't.

2. **Simple heap sort.** Write `heap_sort_with_heap(items)` / `HeapSortWithHeap(items)` with this chapter's `BinaryHeap` class.

    **Takes:** a list, which doesn't change.\
    **Returns:** a new list sorted from smallest to largest.\
    **Example:** \[4, 1, 3\] returns \[1, 3, 4\].\
    **Think about it:** how much extra memory does it use, compared with in-place heap sort?

## 12.6 Radix sort: sorting without comparing

1. **Sort by counting.** Write `counting_sort(items, max_value)` / `CountingSort(items, maxValue)`.

    **Takes:** integers between 0 and the maximum value, both included.\
    **Returns:** a new list with the same values in order.\
    **Rule:** without comparing elements: count how many times each value appears and write them out in order.\
    **Example:** with \[3, 0, 2, 3, 1\] and maximum 3 it returns \[0, 1, 2, 3, 3\].\
    **Think about it:** when does it pay off and when doesn't it? Think about sorting five numbers between 0 and a billion.

2. **Words letter by letter.** Write `radix_sort_words(words)` / `RadixSortWords(words)`.

    **Takes:** lowercase words, all of the same length.\
    **Returns:** a new list in alphabetical order.\
    **Rule:** sort letter by letter, starting with the last, with a stable method at each step.\
    **Example:** `sun`, `map`, `fog`, `mat` becomes `fog`, `map`, `mat`, `sun`.

## 12.7 Choosing a method

1. **Today's topics.** You want the most talked-about topics of the day. Write `top_k_frequent(words, k)` / `TopKFrequent(words, k)`.

    **Takes:** a list of words and a number k.\
    **Returns:** the k most repeated words, from highest to lowest frequency. If two tie, the one that comes first alphabetically goes first.\
    **Example:** with `the`, `of`, `the`, `house`, `of`, `the`, `gold` and k = 2 it returns `the`, `of`.

2. **The job queue, with what the language already has.** Write `schedule(tasks)` / `Schedule(tasks)`, which serves chapter 10's job queue with `heapq` (Python) / `PriorityQueue` (C#).

    **Takes:** pairs of name and priority.\
    **Returns:** the names in the order they're served: the highest priority first and, if they tie, the one that arrived first.\
    **Example:** with report (2), alert (5), and coffee (1) it returns alert, report, coffee.\
    **Hint:** `heapq` takes out the smallest first, so store the priority with its sign flipped (Python) / `PriorityQueue` takes out the smallest first, so store the priority with its sign flipped (C#), along with the arrival order to break ties.

## 12.8 End-of-chapter challenges

1. **The middle salary.** Answers to a salary survey come in one by one, and at any moment someone asks what the median is so far. Write `RunningMedian`.

    **It should have:** `add(value)` / `Add(value)` and `median()` / `Median()`. With an even number of values, the median is the average of the two in the middle.\
    **Example:** after 500 the median is 500; after 300, 400; after 800, 500; and after 400, 450.\
    **Hint:** split the data into two heaps, a max-heap with the lower half and a min-heap with the upper half, and keep them balanced.

2. **Messages almost in order.** Because of network delays, each message arrived at most k places before or after where it belonged. Write `sort_nearly_sorted(items, k)` / `SortNearlySorted(items, k)`.

    **Takes:** the message numbers in the order they arrived, and k.\
    **Returns:** a new list in order.\
    **Rule:** O(n log k).\
    **Example:** with \[2, 1, 4, 3, 6, 5\] and k = 1 it returns \[1, 2, 3, 4, 5, 6\].\
    **Hint:** how many messages do you have to look at to be sure which one goes first?

3. **Hybrid quicksort.** Write `hybrid_quicksort(items, cutoff)` / `HybridQuicksort(items, cutoff)`.

    **Takes:** a list, which it sorts in place, and a cutoff size.\
    **Rule:** it works like quicksort, but when a piece has fewer than `cutoff` elements it sorts it with insertion sort.\
    **To measure:** try several values of `cutoff`, for example 4, 8, 16, and 32, and find which one is fastest on your computer.
