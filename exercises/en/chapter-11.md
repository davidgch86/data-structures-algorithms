# Chapter 11: Elementary Sorting — exercises

Each section of the chapter has its own practice exercises. Try to solve them before you look at the solution.

Solutions:

- Python: [`python/src/dsa/chapter11/solutions/`](../../python/src/dsa/chapter11/solutions/)
- C#: [`csharp/src/Chapter11/Solutions/`](../../csharp/src/Chapter11/Solutions/)

## 11.1 What sorting means

1. **Is it already sorted?** Write `is_sorted(items)` / `IsSorted(items)`.

    **Takes:** a list.\
    **Returns:** `True` / `true` if no value is smaller than the one before it.\
    **Rule:** at most n − 1 comparisons.\
    **Example:** \[1, 2, 2, 5\] returns `True` / `true`; \[3, 1\] returns `False` / `false`.

2. **Count the disorder.** An **inversion** is a pair of positions i < j with `items[j] < items[i]`. Write `count_inversions(items)` / `CountInversions(items)`.

    **Takes:** a list.\
    **Returns:** how many inversions it has.\
    **Example:** \[3, 1, 2\] has 2: the pair (3, 1) and the pair (3, 2).\
    **Expected answer:** how many a sorted list has and how many a reversed list of n elements has.

## 11.2 Bubble sort, improved bubble sort, and sinking sort

1. **From largest to smallest.** Write `sinking_sort_descending(items)` / `SinkingSortDescending(items)`.

    **Takes:** a list, which it sorts in place from largest to smallest.\
    **Example:** \[3, 1, 2\] becomes \[3, 2, 1\].\
    **Think about it:** what's the only thing you have to change in sinking sort?

2. **Cocktail sort.** Cocktail sort alternates a sinking pass, from left to right, and a bubble pass, from right to left. It stops when a whole round changes nothing. Write `cocktail_sort(items)` / `CocktailSort(items)`.

    **Takes:** a list, which it sorts in place.\
    **Returns:** the comparisons and the moves, like the methods in the section.\
    **Expected answer:** a list on which it makes fewer comparisons than improved bubble sort. Try lists where the largest is at the start.

## 11.3 Selection sort: by swapping and by counting

1. **Only the k smallest.** Write `smallest_k(items, k)` / `SmallestK(items, k)`.

    **Takes:** a list and a number k.\
    **Returns:** a new list with the k smallest, in order.\
    **Rule:** do only the first k passes of selection sort.\
    **Example:** with \[7, 2, 9, 4, 1\] and k = 3 it returns \[1, 2, 4\].\
    **Think about it:** what does it cost, in terms of n and k?

2. **Places in a ranking.** Write `ranks(items)` / `Ranks(items)`, with the counting idea.

    **Takes:** a list of grades.\
    **Returns:** the place of each grade, in the same order: 1 is the highest, and equal grades share the best place.\
    **Example:** \[70, 95, 80, 95\] returns \[4, 1, 3, 1\].\
    **Hint:** a grade's place is one more than the number of grades higher than it.

## 11.4 Insertion sort

1. **Add without messing up the order.** Write `insert_sorted(items, value)` / `InsertSorted(items, value)`: a single step of insertion sort.

    **Takes:** an already sorted list and a value.\
    **Does:** adds the value in its place; it returns nothing.\
    **Example:** in \[1, 3, 5\], adding 4 leaves \[1, 3, 4, 5\].

2. **Binary insertion sort.** Binary insertion sort finds the place of each element with binary search (chapter 5) instead of comparing it one by one. Write `binary_insertion_sort(items)` / `BinaryInsertionSort(items)`.

    **Takes:** a list, which it sorts in place.\
    **Returns:** how many comparisons it made.\
    **Example:** \[5, 2, 4, 1, 3\] gets sorted with 7 comparisons.\
    **Think about it:** if it compares so little, why is the method still O(n²)?

## 11.5 Comparing the methods

1. **The best and the worst case.** Write `best_and_worst(sort, n)` / `BestAndWorst(sort, n)`.

    **Takes:** one of the chapter's methods and a size n.\
    **Returns:** two numbers: the comparisons on the list 0, 1, …, n − 1, already sorted, and on a reversed list of n elements.\
    **Example:** with n = 10, insertion sort gives 9 and 45; selection sort, 45 and 45.\
    **To check:** try it with each method and compare with table 11.1.

2. **Who moves the least?** Write `fewest_moves(n, seed)` / `FewestMoves(n, seed)`.

    **Takes:** a size and a seed for the random number generator.\
    **Does:** generates a random list of n distinct values and sorts it with each method, using a copy for each one.\
    **Returns:** the name of the method that made the fewest moves, with the names in the measurement table.\
    **Think about it:** does the winner surprise you? Compare it with who makes the fewest comparisons.

## 11.6 Sorting in your language

1. **By grade and by name.** With students who have a name and a grade, write `by_grade_then_name(students)` / `ByGradeThenName(students)`.

    **Takes:** a list of students.\
    **Returns:** a new list with the highest grades first and, for the same grade, in alphabetical order.\
    **Example:** with Luis 85, Ana 90, and Beto 85 it returns Ana, Beto, Luis.

2. **By grade, keeping the arrival order.** Write `by_grade_keeping_order(students)` / `ByGradeKeepingOrder(students)`.

    **Returns:** a new list with the grades from highest to lowest and, for the same grade, in the order they came in.\
    **Example:** with the same list it returns Ana, Luis, Beto.\
    **Think about it:** what property of your language's sort makes this possible?

## 11.7 End-of-chapter challenges

1. **The bookshelf.** You sort a shelf by walking along it. If the book in front of you fits with the one on its left, you take a step to the right; if not, you swap them and take a step to the left. Write `gnome_sort(items)` / `GnomeSort(items)`, known as *gnome sort*.

    **Takes:** a list, which it sorts in place.\
    **Example:** \[3, 1, 2\] becomes \[1, 2, 3\].\
    **Think about it:** which method in this chapter does it resemble?

2. **Odds and evens.** Write `odd_even_sort(items)` / `OddEvenSort(items)`.

    **Takes:** a list, which it sorts in place.\
    **Rule:** compare and swap the pairs of positions (1, 2), (3, 4)… and then (0, 1), (2, 3)…, and repeat until a round changes nothing.\
    **Think about it:** the comparisons in each phase don't depend on each other, so they could be done in parallel.

3. **Mixed-up lockers.** Each backpack has a different number, but they ended up out of order. With each move you swap any two backpacks, not necessarily neighbors. Write `min_swaps_to_sort(items)` / `MinSwapsToSort(items)`.

    **Takes:** a list of distinct integers.\
    **Returns:** the fewest swaps needed to sort it.\
    **Example:** \[4, 3, 2, 1\] returns 2; \[2, 3, 1\] also returns 2.\
    **Hint:** follow where each backpack has to go. Cycles form, and a cycle of k backpacks is fixed with k − 1 swaps.
