# Chapter 5: answers to the questions without code

## 5.4, question 1

For 64 disks you need 2⁶⁴ − 1 = 18,446,744,073,709,551,615 moves. At one move per second, that's about **585 billion years**, more than 40 times the age of the universe.

## 5.6, question 2

For fib(10), the version without memory is called 1 time with 10, 1 with 9, 2 with 8, 3 with 7, 5 with 6, 8 with 5, 13 with 4, 21 with 3, 34 with 2, 55 with 1, and 34 with 0. The counts form the Fibonacci sequence itself: for k ≥ 1, the subproblem fib(k) is solved fib(n − k + 1) times.

## 5.7, question 1

(a) T(n) = 4 T(n / 2) + n. Here a = 4, b = 2, and n^(log₂ 4) = n². Since f(n) = n grows more slowly than n², the leaves win: **O(n²)**.

(b) T(n) = 2 T(n / 2) + n². Here n^(log₂ 2) = n. Since f(n) = n² grows faster, the root wins: **O(n²)**.

(c) T(n) = T(n / 2) + n. Here n^(log₂ 1) = n⁰ = 1. Since f(n) = n grows faster, the root wins: **O(n)**. Intuition: n + n/2 + n/4 + … is less than 2n.

## 5.7, question 2

The recurrence is T(n) = 3 T(n / 3) + c · n. With a = 3 and b = 3, n^(log₃ 3) = n, the same as f(n): a tie, so the cost is **O(n log n)**, the same as merge sort with halves.
