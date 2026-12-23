# Chapter 2: answers to the analysis questions

The solutions with code are in `python/src/dsa/chapter02/solutions/` and `csharp/src/Chapter02/Solutions/`, with their tests. Here are the answers to the questions that don't need code.

## 2.3, question 2

`digit_loop_steps(n)` is equal to the number of digits in n (and 0 for n = 0). Each pass removes one digit. Since the number of digits in n is approximately log₁₀ n, the loop is O(log n).

## 2.5 Big O notation

**1.** 7n + 20 is O(n). 3n² + 5n + 1 is O(n²). 100 is O(1). n + n log n is O(n log n). 2ⁿ + n¹⁰ is O(2ⁿ): for small n, n¹⁰ is larger, but from n = 59 on, the exponential stays ahead forever. n(n + 1) / 2 is O(n²).

**2.** For n ≥ 1, 3n ≤ 3n², so 2n² + 3n ≤ 2n² + 3n² = 5n². With c = 5 and n₀ = 1, the definition is satisfied. `find_n0(lambda n: 2*n*n + 3*n, lambda n: n*n, 5)` returns 1. It also works with c = 3, from n₀ = 3.

**3.** (a) True: n² is a ceiling for n, although not the tightest one. (b) False: n² / (n log n) = n / log n grows without limit, so no constant is enough. (c) True: 1,000 doesn't depend on n; c = 1,000 is enough. (d) True: log n grows more slowly than n.

## 2.6, question 1

`doubling_steps(target)` is ⌈log₂ target⌉: doubling from 1 until you reach a number is the same as halving that number until you get to 1, but backward. To pass a million you have to double 20 times (2²⁰ = 1,048,576).

## 2.6, question 2

Each new element doubles the number of subsets: the ones you already had (without the element) plus a copy of each one with the element. Starting with 1 (the empty set) and doubling n times, you get 2ⁿ.

## 2.6, question 3

1, log n, √n, n, n log n, n², n³, 2ⁿ, n!.

## 2.8, question 1

(a) O(n). (b) O(1): it's always 100 passes, whatever n is. (c) O(n²). (d) O(log n): i doubles on every pass. (e) O(n log n): n passes, each with an O(log n) binary search. (f) O(n): O(n) + O(n) = O(2n) = O(n).

## Challenge 3

(a) It looks for two elements of a sorted list that add up to `target`, moving one index from each end toward the center. (b) In the worst case there is no such pair: each pass does one addition and one or two comparisons and moves an index, and there are at most n − 1 passes, because the indexes get one position closer on each pass. That's about 4n basic operations. (c) O(n). (d) With `doubling_ratios(lambda d: has_pair_with_sum(d, -1), 100_000, 4)` the ratios get close to 2.
