# Chapter 1: Your Toolbox — exercises

Each section of the chapter has its own practice exercises. Try to solve them before you look at the solution.

Solutions:

- Python: [`python/src/dsa/chapter01/solutions/`](../../python/src/dsa/chapter01/solutions/)
- C#: [`csharp/src/Chapter01/Solutions/`](../../csharp/src/Chapter01/Solutions/)

## 1.3 Values, decisions, and loops

1. **FizzBuzz.** A group of friends is counting out loud, but whoever lands on a multiple of 3 says "Fizz," on a multiple of 5 says "Buzz," and on a multiple of both says "FizzBuzz." Write `fizzbuzz(n)` / `FizzBuzz(n)`, which records everything you'd hear while counting from 1 to n.

    **Takes:** an integer n, from 1 up.\
    **Returns:** a list of strings, in order: the number written as a string, or the word that replaces it.\
    **Example:** for 15, the list starts with `"1"`, `"2"`, `"Fizz"`, `"4"`, `"Buzz"` and ends with `"FizzBuzz"`.\
    **Hint:** check the case of multiples of both 3 and 5 first; otherwise you'd never get to say "FizzBuzz."

2. **Add up the digits.** Write `sum_digits(n)` / `SumDigits(n)`, which adds up the digits of a whole number without converting it to a string.

    **Takes:** an integer.\
    **Returns:** the sum of its digits.\
    **Example:** for 4096 it returns 19, because 4 + 0 + 9 + 6 = 19.\
    **Hint:** `n % 10` is the last digit, and integer division by 10 removes it. Repeat until the number reaches 0.

3. **Leap year?** A payroll system needs to know whether February has 29 days. Years divisible by 4 are leap years, but century years (divisible by 100) are leap years only if they are also divisible by 400. Write `is_leap_year(year)` / `IsLeapYear(year)`.

    **Takes:** the year, as an integer.\
    **Returns:** `True` / `true` if it's a leap year and `False` / `false` if it isn't.\
    **Example:** 2024 and 2000 are leap years; 1900 isn't.

## 1.4 The collections your language already has

1. **The best-selling dish.** A diner writes down every dish it sells. Write `most_frequent(words)` / `MostFrequent(words)`, which tells you which one sold the most.

    **Takes:** the list of words written down, with at least one.\
    **Returns:** the word that appears most often. In a tie, the one written down first wins.\
    **Example:** for `rice`, `coffee`, `rice`, `beans`, and `coffee` it returns `rice`: it ties with `coffee`, but it was written down first.\
    **Hint:** use a dictionary to count, and then walk the original list to pick the winner.

2. **Repeated guests.** Some names were added to a guest list twice. Write `dedupe_keep_order(items)` / `DedupeKeepOrder(items)`, which leaves each name only once.

    **Takes:** a list of elements, with or without duplicates.\
    **Returns:** a new list with each element once, in the order in which it first appeared. Unlike `unique_sorted` / `UniqueSorted`, it doesn't sort it.\
    **Example:** `Ana`, `Luis`, `Ana`, `Sofía`, `Luis` gives `Ana`, `Luis`, `Sofía`.\
    **Hint:** use a set to remember what you've already seen.

3. **Invert a dictionary.** Write `invert(mapping)` / `Invert(mapping)`, which turns a dictionary around: the values become keys.

    **Takes:** a dictionary.\
    **Returns:** a new dictionary where each original value points to the list of keys that had it, in the order in which they appeared.\
    **Example:** `{"Ana": "B", "Luis": "A", "Sofía": "B"}` gives `{"B": ["Ana", "Sofía"], "A": ["Luis"]}`.

## 1.5 Classes, interfaces, and generics

1. **A new shape.** Create the `Square` shape, which stores its side and computes its area like the other shapes in this section. Then pass it to `total_area` / `TotalArea` along with other shapes.

    **What should happen:** `total_area` / `TotalArea` accepts it without changing a single line of that function.\
    **Example:** a square with side 3 has area 9.

2. **The last one, or a default.** Write the generic function `last_or_default(items, default)` / `LastOrDefault(items, defaultValue)`, which works for lists of any type.

    **Takes:** a list and a default value of the same type as its elements.\
    **Returns:** the last element of the list, or the default value if the list is empty.\
    **Example:** with \[3, 7, 9\] and 0 it returns 9; with an empty list and 0 it returns 0.

3. **The door counter.** At the entrance to an event, people are counted with a click counter. Write the class `TallyCounter`, which starts at 0.

    **It should have:** `click()` / `Click()`, which adds one; `reset()` / `Reset()`, which goes back to zero; and `count` / `Count`, which says how many there are so far.\
    **Rule:** nobody outside can change the count directly; it can only be read.\
    **Example:** after three clicks, `count` / `Count` is 3; after `reset()` / `Reset()`, it's 0.

## 1.6 Walking through data: iterators

1. **Perfect squares.** Write the iterator `squares(limit)` / `Squares(limit)`, which yields the perfect squares.

    **Takes:** a limit.\
    **Yields:** 1, 4, 9, 16… one at a time, as long as they don't exceed `limit`.\
    **Example:** for 30 it yields 1, 4, 9, 16, and 25.

2. **In groups.** Write the iterator `chunked(items, size)` / `Chunked(items, size)`, which splits a sequence into groups.

    **Takes:** a sequence and the size of each group.\
    **Yields:** lists of `size` elements, in order; the last one may be shorter.\
    **Example:** the numbers from 0 to 6 in groups of 3 give \[0, 1, 2\], \[3, 4, 5\], and \[6\].

## 1.7 When something goes wrong: exceptions

1. **Read an age.** Write `parse_age(text)` / `ParseAge(text)`, which turns what someone typed into a form into an age.

    **Takes:** a string, which may have spaces around it.\
    **Returns:** the age as an integer.\
    **Errors:** if the text isn't a number, or if the age isn't between 0 and 150, it raises an exception with a clear message.\
    **Example:** `" 42 "` gives 42; `"abc"` and `"200"` raise an exception.

2. **Transfer without losing money.** Write `transfer(source, target, amount)` / `Transfer(source, target, amount)`, which moves money from one account to another using the operations of `BankAccount`.

    **Takes:** the source account, the target account, and the amount.\
    **Rule:** if the transfer fails (for example, because there isn't enough balance), neither account changes, and the error reaches the caller.\
    **Hint:** think about the order of the two operations: which one of them can fail?

## 1.8 Automated tests: your safety net

1. **Test leap years.** Write at least four tests for your `is_leap_year` / `IsLeapYear` function from section 1.3.

    **What to test:** a year divisible by 4 (2024), one divisible by 100 but not by 400 (1900), one divisible by 400 (2000), and a few ordinary years.\
    **Then:** break the function on purpose, for example by deleting the 400 rule, and check that some test fails.\
    **Think about it:** a few passing tests don't prove the function is correct, only that it works in those cases. That's why it pays to choose the edge cases well.

## 1.9 End-of-chapter challenges

1. **Report cards.** Write a program that prints the report cards of a group of students.

    **Takes:** a list of students, each with a name and grades.\
    **Prints:** one line per student with their average and their result according to `grade_label` / `GradeLabel`. At the end, how many students got each result, counted with a dictionary.

2. **Your first collection.** Write the class `Bag`, which holds elements with duplicates and knows how many times each one is there. Write its tests before the class.

    **It should have:** `add(item)` / `Add(item)`; `count(item)` / `Count(item)`, which says how many times an element is there (0 if it isn't); the total number of elements; and support for `for` / `foreach`.\
    **Example:** after adding `a`, `b`, and `a`, `a` is there 2 times, `c` 0 times, and the total is 3.

3. **Bug detective.** Take any function in this chapter, introduce a small bug (change a `>=` to `>`, or a `+= 1` to `+= 2`), and run the tests.

    **Expected answer:** whether any test caught the bug. If none did, write the missing test and check that it fails now.

Challenges don't have a single solution, so the repository doesn't include the answer; the tests you write are your way of knowing whether you got them right.
