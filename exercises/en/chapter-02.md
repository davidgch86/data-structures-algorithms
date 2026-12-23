# Chapter 2: What an Algorithm Is and How to Measure It — exercises

Each section of the chapter has its own practice exercises. Try to solve them before you look at the solution.

Solutions:

- Python: [`python/src/dsa/chapter02/solutions/`](../../python/src/dsa/chapter02/solutions/)
- C#: [`csharp/src/Chapter02/Solutions/`](../../csharp/src/Chapter02/Solutions/)
- Analysis questions (no code): [`chapter-02-answers.md`](chapter-02-answers.md)

## 2.1 What an algorithm is

1. **The smallest and the largest.** Write `find_min_max(values)` / `FindMinMax(values)`, which finds both ends of a list by walking it only once.

    **Takes:** a list of integers with at least one value.\
    **Returns:** a pair (smallest, largest).\
    **Example:** for \[7, 2, 9, 4\] it returns (2, 9).

2. **The second largest.** Write `second_largest(values)` / `SecondLargest(values)`, which finds the second-largest value without sorting the list.

    **Takes:** a list of integers.\
    **Returns:** the second-largest distinct value.\
    **Errors:** if there aren't at least two distinct values, it raises an exception.\
    **Example:** for \[9, 9, 4\] it returns 4, because the repeated 9 counts only once; for \[5, 5\] it raises an exception.\
    **Hint:** walk the list once while remembering two values, the largest and the second.

## 2.2 The stopwatch: useful, but not enough

1. **Time linear search.** Write `measure_linear_search(sizes)` / `MeasureLinearSearch(sizes)`, which uses `time_it` / `TimeIt` to time linear search in its worst case: searching for a value that isn't there.

    **Takes:** a list of sizes.\
    **Returns:** a list of pairs (size, seconds), one per size.\
    **Try it with:** 10,000, 100,000, and 1,000,000.\
    **Expected answer:** whether multiplying the size by 10 also multiplies the time by roughly 10. Your seconds will differ from another computer's; what matters is the ratio.

## 2.3 Counting steps instead of seconds

1. **Count the pair comparisons.** Write `count_pair_checks(n)` / `CountPairChecks(n)`, which runs two nested loops like the ones in `has_duplicates` / `HasDuplicates` and counts how many times the inner loop runs. Also write `pair_checks_formula(n)` / `PairChecksFormula(n)`, which computes the same thing with the formula n(n − 1) / 2.

    **They take:** the size n.\
    **They return:** the number of comparisons: one by counting them, the other with the formula.\
    **Example:** for 5, both return 10.\
    **To check:** that they agree for every n from 0 to 100.

2. **How many times does it loop?** Write `digit_loop_steps(n)` / `DigitLoopSteps(n)`, which counts how many times the loop `while n > 0: n //= 10` / `while (n > 0) n /= 10;` repeats.

    **Takes:** a non-negative integer.\
    **Returns:** the number of iterations.\
    **Example:** for 4096 it returns 4; for 0, 0.\
    **Think about it:** how is the result related to the number of digits in n?

## 2.5 Big O notation

1. **Simplify.** *(No code.)* Write the big O of each expression: 7n + 20; 3n² + 5n + 1; 100; n + n log n; 2ⁿ + n¹⁰; n(n + 1) / 2.

    **Expected answer:** one big O per expression, dropping the constants and keeping only the fastest-growing term.

2. **With the definition.** Show that 2n² + 3n is O(n²) by finding a constant c and an n₀ that satisfy the definition. Then check your answer with `find_n0(f, g, c)` / `FindN0(f, g, c)`.

    **Expected answer:** the values of c and n₀, and why 2n² + 3n ≤ c · n² for every n from n₀ on.\
    **The function takes:** f, g, and c; **it returns:** the smallest n₀ from which f(n) ≤ c · g(n), or `None` / `null` if it doesn't find one.\
    **Example:** with c = 3, `find_n0` / `FindN0` returns 3.

3. **True or false?** *(No code.)* (a) n is O(n²). (b) n² is O(n log n). (c) 1000 is O(1). (d) log n is O(n).

    **Expected answer:** true or false in each case, with a sentence that explains it.

## 2.6 A map of growth rates

1. **Double until you get there.** Write `doubling_steps(target)` / `DoublingSteps(target)`, which counts how many times you have to double the number 1 to reach or pass `target`.

    **Takes:** a positive integer.\
    **Returns:** the number of doublings.\
    **Example:** for 1000 it returns 10, because 2¹⁰ = 1024.\
    **Think about it:** how is it related to `halving_steps` / `HalvingSteps`? How many doublings does it take to pass one million?

2. **All the subsets.** Write `all_subsets(items)` / `AllSubsets(items)`.

    **Takes:** a list.\
    **Returns:** a list with all of its subsets, each one as a list, starting with the empty one.\
    **Example:** for \[1, 2, 3\] it returns 8 subsets: \[\], \[1\], \[2\], \[1, 2\], \[3\], \[1, 3\], \[2, 3\], and \[1, 2, 3\].\
    **Hint:** start with a list that holds only the empty subset. For each new element, copy all the subsets you already have and add the element to each copy.\
    **Think about it:** why does the result have 2ⁿ subsets?

3. **Order the growth rates.** *(No code.)* Order them from slowest to fastest growth: n², log n, 2ⁿ, 1, n!, n log n, n, n³, √n.

    **Expected answer:** the ordered list.\
    **Hint:** compare them with a large n, like one million, or place them on the figure in this section.

## 2.8 How to analyze code: a recipe

1. **The big O of each fragment.** *(No code.)* Work out the big O of these fragments, where n is the size of the data:

    (a) a loop from 0 to n that does `total += i`;\
    (b) a loop from 0 to 100 that doesn't depend on n;\
    (c) two nested loops, each from 0 to n;\
    (d) a loop that does `i *= 2` while `i < n`, starting at 1;\
    (e) a loop from 0 to n that calls `binary_search` / `BinarySearch` on a list of n elements inside;\
    (f) a loop from 0 to n followed by another loop from 0 to n.

    **Expected answer:** one big O per fragment, using the recipe in this section.

2. **List versus set.** Write both versions of `common_elements` / `CommonElements` from this section, one with a list and one with a set, and time them with `time_it` / `TimeIt`.

    **They take:** two lists of integers.\
    **They return:** the list of elements of the first that are also in the second.\
    **Example:** with \[1, 2, 3, 4\] and \[3, 4, 5\] they return \[3, 4\].\
    **Expected answer:** with lists of 10,000 elements, how many times faster the set version is.

3. **Two that add up.** Write `has_pair_with_sum(sorted_items, target)` / `HasPairWithSum(sortedItems, target)`. The obvious solution, with two loops, is O(n²); yours should be O(n).

    **Takes:** a **sorted** list of integers and a target value.\
    **Returns:** `True` / `true` if two elements, in different positions, add up to the target.\
    **Example:** with \[1, 3, 5, 8, 11\], for 13 it returns `True` / `true` (5 + 8) and for 10, `False` / `false`.\
    **Hint:** put a finger on each end of the list. If the sum is too large, move the right one; if it's too small, the left one.

## 2.9 Measuring to confirm: the doubling test

1. **The doubling test in action.** Write `compare_duplicate_checks(start, rounds)` / `CompareDuplicateChecks(start, rounds)`, which uses `doubling_ratios` / `DoublingRatios` with `has_duplicates` / `HasDuplicates` and with `has_duplicates_fast` / `HasDuplicatesFast`.

    **Takes:** the starting size and how many times to double it.\
    **Returns:** a dictionary from the name of each function to its list of ratios T(2n) / T(n).\
    **Expected answer:** whether the ratios get close to 4 in the O(n²) version and to 2 in the O(n) one.\
    **Think about it:** try your language's sort function too. What ratio do you expect for O(n log n)?

## 2.10 End-of-chapter challenges

1. **Timing table.** Write `timing_table(algorithms, sizes)` / `TimingTable(algorithms, sizes)`, which times several algorithms with several sizes.

    **Takes:** a dictionary from the name of each algorithm to the function, and a list of at least five sizes.\
    **Returns:** a list with one row per size. Each row is a dictionary with the size, under the key `"n"`, and the seconds of each algorithm, under its name.\
    **Then:** print it with aligned columns and, if you're up for it, plot it.

2. **When does the linear one win?** One algorithm takes 100n steps and another n². Write `crossover(f, g)` / `Crossover(f, g)`, which finds from which n one function stays above the other for good.

    **Takes:** two functions of n, f and g.\
    **Returns:** the smallest n from which f(n) > g(n) and stays that way.\
    **Expected answer:** from which n the quadratic one takes more steps than the linear one, and from which n 2ⁿ passes n³.\
    **Hint:** walk n up from 1 and remember the last n where f didn't beat g.

3. **The full analysis.** Take `has_pair_with_sum` / `HasPairWithSum` and do what a good engineer would do.

    **Expected answer:** (a) a sentence saying what it does; (b) how many basic operations it does in the worst case; (c) its big O; and (d) the doubling test that confirms it.
