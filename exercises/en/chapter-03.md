# Chapter 3: Recursion in Depth — exercises

Each section of the chapter has its own practice exercises. Try to solve them before you look at the solution.

Solutions:

- Python: [`python/src/dsa/chapter03/solutions/`](../../python/src/dsa/chapter03/solutions/)
- C#: [`csharp/src/Chapter03/Solutions/`](../../csharp/src/Chapter03/Solutions/)

## 3.1 The two parts of every recursive function

1. **Add up to n.** Write `sum_to(n)` / `SumTo(n)`, which adds the numbers from 1 to n recursively, without loops.

    **Takes:** an integer n ≥ 0.\
    **Returns:** 1 + 2 + … + n; for 0, it returns 0.\
    **Example:** for 4 it returns 10.\
    **Hint:** the sum up to n is n plus the sum up to n − 1.

2. **Count digits.** Write `count_digits(n)` / `CountDigits(n)`, which counts the digits of a number recursively.

    **Takes:** an integer.\
    **Returns:** how many digits it has.\
    **Example:** for 4096 it returns 4; for 7, 1.\
    **Hint:** a number below 10 has one digit; otherwise, it has one more than the number without its last digit.

3. **Powers.** Write `power(base, exponent)` / `Power(baseValue, exponent)`, which computes a power recursively.

    **Takes:** the base and a non-negative integer exponent.\
    **Returns:** the base raised to the exponent.\
    **Example:** 2 to the 10th is 1024.\
    **Hint:** b⁰ = 1, and b to the n is b times b to the n − 1.

## 3.2 What happens inside: the call stack

1. **Follow the stack.** Write `sum_to_trace(n)` / `SumToTrace(n)`, which records the calls of `sum_to` / `SumTo` the way `factorial_trace` / `FactorialTrace` does.

    **Takes:** n.\
    **Returns:** the sum and a list of lines of text: one when each call calls the next one and another when it returns its result, indented two spaces per level.\
    **Example:** for 3, the first line is `sum_to(3) calls sum_to(2)` / `SumTo(3) calls SumTo(2)` and the last one, `sum_to(3) returns 6` / `SumTo(3) returns 6`.\
    **To compare:** draw the stack for n = 3 by hand and compare it with what your function returns.

2. *(Python only.)* **How deep can it go?** Write `max_depth_reached(limit)`, which calls itself until it reaches `limit` or until Python raises `RecursionError`.

    **Takes:** the depth you want to try.\
    **Returns:** the depth it reached.\
    **Expected answer:** what you get with `limit = 100_000`. With Python's default settings, it ends up close to 1000.\
    **Hint:** catch `RecursionError` with `try` and `except`.

## 3.3 How to think recursively

1. **Backwards.** Write `reverse_string(text)` / `ReverseString(text)`, which reverses a string recursively.

    **Takes:** a string.\
    **Returns:** the string backwards.\
    **Example:** `"hello"` gives `"olleh"`.\
    **Hint:** the reversed string is the rest reversed, followed by the first letter.

2. **Count occurrences.** Write `count_occurrences(items, target)` / `CountOccurrences(items, target)`, which counts recursively how many times a value appears.

    **Takes:** a list and the value to look for.\
    **Returns:** how many times it appears.\
    **Example:** 3 appears 3 times in \[3, 1, 3, 3\].

3. **Greatest common divisor.** Write `gcd(a, b)` / `Gcd(a, b)` with Euclid's algorithm: the GCD of a and b is the GCD of b and the remainder of a divided by b, and the GCD of a and 0 is a. It's one of the oldest known algorithms: it appears in Euclid's *Elements*, more than two thousand years ago.

    **Takes:** two integers.\
    **Returns:** their greatest common divisor, always positive.\
    **Example:** for 48 and 18 it returns 6.

## 3.4 Indirect recursion and multiple recursion

1. **Zeros and ones.** Write `binary_strings(length)` / `BinaryStrings(length)`, which generates every string of zeros and ones of a given length.

    **Takes:** the length.\
    **Returns:** a list with every string of that length.\
    **Example:** for 2 it returns `00`, `10`, `01`, and `11`.\
    **Think about it:** how many are there of length n?

2. **The courier's routes.** A courier leaves the top-left corner of a grid-shaped neighborhood and has to reach the bottom-right one. To avoid going out of the way, they only move right or down. Write `count_paths(rows, cols)` / `CountPaths(rows, cols)`.

    **Takes:** the number of rows and columns of corners.\
    **Returns:** how many different routes there are.\
    **Example:** with 2 rows and 3 columns there are 3 routes; with 3 and 3, 6.\
    **Hint:** the courier reached the last corner either from above or from the left.\
    **Think about it:** does it repeat work like Fibonacci?

## 3.6 Tail recursion, loops, and when not to use recursion

1. **From tail recursion to a loop.** Write `sum_list_tail(values, index, accumulator)` / `SumListTail(values, index, accumulator)`, a tail-recursive sum. Then translate it step by step into a loop in `sum_list_loop(values)` / `SumListLoop(values)`.

    **They take:** the list of numbers (the tail version also takes the current position and the running total, both starting at 0).\
    **They return:** the sum of the list.\
    **Example:** for \[4, 8, 9\], both return 21.

2. **Russian multiplication with a loop.** Write `russian_multiply_iterative(a, b)` / `RussianMultiplyIterative(a, b)`, the same Russian multiplication from this section but with a `while` loop.

    **Takes:** two non-negative integers.\
    **Returns:** their product.\
    **Example:** 13 times 24 is 312.

## 3.7 End-of-chapter challenges

1. **Division by subtraction.** Write `divide_by_subtraction(dividend, divisor)` / `DivideBySubtraction(dividend, divisor)`, which does integer division using only subtraction and recursion.

    **Takes:** two non-negative integers.\
    **Returns:** the integer quotient.\
    **Errors:** if the divisor is 0, it raises your language's division-by-zero exception; write a test that checks it.\
    **Example:** 17 divided by 5 is 3.

2. **Sort from largest to smallest.** Write `sort_descending(values)` / `SortDescending(values)` recursively: the result is the largest element followed by the sorted list of the rest.

    **Takes:** a list of integers.\
    **Returns:** a new list, from largest to smallest.\
    **Example:** \[3, 9, 1, 7\] gives \[9, 7, 3, 1\].\
    **Think about it:** what does it cost? In chapter 11 you'll recognize it as selection sort.

3. **Family photos.** You want a photo of every possible order of the people in a row. Write `permutations(text)` / `Permutations(text)`, where each letter of the string is a person.

    **Takes:** a string.\
    **Returns:** the list of every possible order of its letters.\
    **Example:** for `"abc"` there are six: `abc`, `acb`, `bac`, `bca`, `cab`, and `cba`.\
    **Hint:** each letter can go first; behind it goes every possible order of the others.\
    **Think about it:** how many photos do you need for n people?
