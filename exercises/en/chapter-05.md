# Chapter 5: Divide and Conquer — exercises

Each section of the chapter has its own practice exercises. Try to solve them before you look at the solution.

Solutions:

- Python: [`python/src/dsa/chapter05/solutions/`](../../python/src/dsa/chapter05/solutions/)
- C#: [`csharp/src/Chapter05/Solutions/`](../../csharp/src/Chapter05/Solutions/)
- Questions without code: [`chapter-05-answers.md`](chapter-05-answers.md)

## 5.1 Divide, conquer, and combine

1. **Smallest and largest by halves.** Write `min_max(values)` / `MinMax(values)`, which finds the smallest and the largest at the same time by splitting the list into halves, like `max_value` / `MaxValue`.

    **Takes:** a list of integers.\
    **Returns:** the pair (smallest, largest).\
    **Errors:** if the list is empty, it raises an exception.\
    **Example:** for \[7, 2, 9, 4\] it returns (2, 9).\
    **Hint:** combine the answers of the two halves: the smaller of the two smallest and the larger of the two largest.

2. **Add by halves.** Write `sum_halves(values)` / `SumHalves(values)`, which adds up a list by splitting it into two halves.

    **Takes:** a list of integers.\
    **Returns:** the sum; for an empty list, 0.\
    **Example:** for \[4, 8, 9\] it returns 21.

## 5.2 Binary search, now recursive

1. **The first copy.** Write `first_occurrence(values, target)` / `FirstOccurrence(values, target)`, a recursive binary search that finds the **first** copy of a value.

    **Takes:** a sorted list that may have duplicates, and the value to look for.\
    **Returns:** the position of the first copy, or −1 if it isn't there.\
    **Example:** in \[1, 2, 2, 2, 3\], the 2 first appears at position 1; 5 gives −1.\
    **Hint:** when the middle one is equal, don't stop: there may be another copy to the left.

2. **Integer square root.** Write `integer_sqrt(n)` / `IntegerSqrt(n)`, which searches for the root with binary search between 0 and n, without using the library's square root.

    **Takes:** an integer n ≥ 0.\
    **Returns:** the largest r such that r × r ≤ n.\
    **Example:** for 17 it returns 4; for 16, also 4.

## 5.3 Fast exponentiation

1. **Power with remainder.** Write `power_mod(base, exponent, modulus)` / `PowerMod(baseValue, exponent, modulus)`, which computes the remainder of bᵉ divided by m with fast exponentiation, taking the remainder at each step so the numbers never grow.

    **Takes:** the base, the exponent (≥ 0), and the modulus.\
    **Returns:** bᵉ mod m.\
    **Example:** 3²⁰⁰ mod 7 is 2.\
    **To check:** compare your results with `pow(base, exponent, modulus)` (Python) / `BigInteger.ModPow` (C#).

2. **Count multiplications.** Write `multiplications(exponent)` / `Multiplications(exponent)`, which says how many multiplications `fast_power` / `FastPower` does for an exponent.

    **Takes:** the exponent.\
    **Returns:** the number of multiplications.\
    **Example:** for 10 it returns 6.\
    **Expected answer:** how many there are for 1024, and how that compares with the 1023 of multiplying one at a time.

## 5.4 The Towers of Hanoi

1. **Count the moves.** Write `hanoi_count(n)` / `HanoiCount(n)`, which computes how many moves are needed using the recurrence M(n) = 2 M(n − 1) + 1, without generating the list.

    **Takes:** the number of disks.\
    **Returns:** the number of moves.\
    **Example:** for 3 it returns 7.\
    **Think about it:** how many years would it take to move 64 disks at one move per second?

2. **Is it a valid solution?** Write `is_valid_solution(n, moves)` / `IsValidSolution(n, moves)`, which checks a list of moves by simulating the pegs with three stacks.

    **Takes:** the number of disks and the list of moves, each one a pair (from, to) with the pegs `"A"`, `"B"`, and `"C"`.\
    **Returns:** `True` / `true` if no disk ever lands on a smaller one and at the end all of them are on C.\
    **Example:** what `hanoi(2, "A", "C", "B")` / `Hanoi(2, "A", "C", "B")` returns is valid; moving from A to C twice isn't.

## 5.5 Merge sort

1. **Sort by a key.** Write `merge_sort_by(values, key)` / `MergeSortBy(values, key)`, a merge sort that compares `key(value)` instead of the values.

    **Takes:** a list and a function that gives the key of each element.\
    **Returns:** a new list, sorted by key. Elements with the same key keep their original order.\
    **Example:** `sun`, `moon`, `sea`, `cloud` sorted by length give `sun`, `sea`, `moon`, `cloud`: `sun` stays before `sea`.

2. **Merge three.** Write `merge_three(a, b, c)` / `MergeThree(a, b, c)`, which merges three sorted lists using `merge` / `Merge` twice.

    **Takes:** three sorted lists.\
    **Returns:** a single sorted list with all their elements.\
    **Example:** \[1, 4\], \[2, 5\], and \[3, 6\] give \[1, 2, 3, 4, 5, 6\].

## 5.6 When the subproblems repeat

1. **Fibonacci with memory.** Write `fibonacci_memo(n)` / `FibonacciMemo(n)`, a recursive Fibonacci that stores each result in a dictionary and reuses it.

    **Takes:** n.\
    **Returns:** the nth Fibonacci number.\
    **Example:** fib(90) = 2,880,067,194,370,816,120, and it should come out instantly.

2. **How many times does it repeat?** Write `repeated_subproblems(n)` / `RepeatedSubproblems(n)`, which counts how many times the version **without** memory is called with each argument.

    **Takes:** n.\
    **Returns:** a dictionary from each argument to how many times it was called with it.\
    **Example:** for 5: 5 and 4 once, 3 twice, 2 three times, 1 five times, and 0 three times.\
    **Think about it:** what sequence do those counts form?

## 5.7 The master theorem, without fear

1. **Apply the theorem.** *(No code.)* Use the master theorem to solve: (a) T(n) = 4 T(n / 2) + n; (b) T(n) = 2 T(n / 2) + n²; (c) T(n) = T(n / 2) + n.

    **Expected answer:** for each one, the values of a, b, and d, which of the three cases applies, and the final big O.

2. **Split into thirds.** *(No code.)* An algorithm splits the problem into three thirds, solves all three, and combines them in linear time.

    **Expected answer:** its recurrence and its cost in big O notation.

Answers in the repository: `exercises/en/chapter-05-answers.md`.

## 5.8 The maximum-sum subarray

1. **Where's the best stretch?** Write `max_subarray_range(values)` / `MaxSubarrayRange(values)`, which, besides the sum, says where the best stretch starts and ends.

    **Takes:** a list of integers with at least one value.\
    **Returns:** (start, end, sum), where the stretch goes from position start up to just before end, like a *slice*.\
    **Example:** for the sales in this section it returns (2, 6, 9): from position 2 to 5, 6 − 2 + 4 + 1 = 9.\
    **Hint:** each half and the crossing part also return their bounds; keep the ones of the best.

## 5.9 End-of-chapter challenges

1. **Karatsuba.** Write `karatsuba(x, y)` / `Karatsuba(x, y)`, which multiplies two integers with only three recursive products.

    **Takes:** two non-negative integers.\
    **Returns:** their product.\
    **Example:** 1234 times 5678 is 7,006,652.\
    **Hint:** split each number into a high and a low half (x = a · 10ᵐ + b, y = c · 10ᵐ + d) and compute a · c, b · d, and (a + b)(c + d). The middle term, a · d + b · c, comes from subtracting the first two from the third.

2. **Count inversions.** An inversion is a pair of positions i < j with values\[i\] > values\[j\]. Write `count_inversions(values)` / `CountInversions(values)`, which counts them in O(n log n) by modifying `merge_sort` / `MergeSort`. It's useful, for example, to measure how similar two rankings are.

    **Takes:** a list of integers.\
    **Returns:** the number of inversions.\
    **Example:** \[3, 1, 2\] has 2; \[4, 3, 2, 1\], 6.\
    **Hint:** when, during the merge, an element from the right half goes first, it jumps over all the ones left in the left half.

3. **Kadane.** Write `kadane(values)` / `Kadane(values)`, the maximum-sum subarray in O(n).

    **Takes:** a list of integers with at least one value.\
    **Returns:** the largest sum of a non-empty stretch.\
    **Example:** for the sales in section 5.8 it returns 9, just like `max_subarray` / `MaxSubarray`.\
    **Hint:** walk the list once, keeping the best sum that ends at the current position: either you extend the previous stretch or you start a new one.
