# Chapter 8: Abstract Data Types — exercises

Each section of the chapter has its own practice exercises. Try to solve them before you look at the solution.

Solutions:

- Python: [`python/src/dsa/chapter08/solutions/`](../../python/src/dsa/chapter08/solutions/)
- C#: [`csharp/src/Chapter08/Solutions/`](../../csharp/src/Chapter08/Solutions/)

## 8.1 What an ADT is

1. **A counter with a limit.** Write the class `BoundedCounter`: a counter that starts at 0 and never goes past a limit.

    **Created with:** the limit, which can't be negative.\
    **It should have:** `increment()` / `Increment()`, which adds one if there's room and returns `True` / `true` if it did or `False` / `false` if it was already full; `reset()` / `Reset()`, which goes back to 0; and `value` / `Value`, read-only.\
    **Rule:** nobody outside the class can set the counter to an out-of-range value.\
    **Example:** with limit 2, the first two `increment` calls return `True` / `true`, the third `False` / `false`, and the value stays at 2.

## 8.2 Writing the contract: the List ADT

1. **Functions that only know the contract.** Write `index_of(items, target)` / `IndexOf(items, target)` and `remove_all(items, target)` / `RemoveAll(items, target)` using **only** the operations of the List ADT.

    **They take:** a list that honors the ADT and a value.\
    **`index_of` / `IndexOf` returns:** the position of the first copy of the value, or −1 if it isn't there.\
    **`remove_all` / `RemoveAll`:** removes every copy and returns how many it removed.\
    **Example:** in the list `a`, `b`, `a`, `b`, the first `b` is at position 1; removing the `a`s returns 2 and leaves 2 elements.\
    **To check:** try them with the two implementations in the following sections without changing a line.

## 8.3 A static implementation

1. **Insert in the middle.** Write `InsertableFixedList`, a subclass of `FixedList` with the method `insert(index, item)` / `Insert(index, item)`.

    **Takes:** the position where the new element goes (from 0 to the current size) and the element.\
    **Does:** shifts the elements from `index` on one slot to the right and puts the new one in the gap. If the list is full or the position isn't valid, it raises an exception.\
    **Example:** in the list `a`, `c`, inserting `b` at position 1 leaves `a`, `b`, `c`.\
    **Think about it:** what does it cost?

## 8.4 A dynamic implementation: the array that grows

1. **Growing by one.** Write `copies_growing_by_one(n)` / `CopiesGrowingByOne(n)`, which counts how many copies an array makes if it grows by **one** slot every time it fills up.

    **Takes:** how many elements are added.\
    **Returns:** the total number of elements copied.\
    **Example:** for 1000 it returns 499,500.\
    **Expected answer:** how it compares with `DynamicArray`, which doubles its capacity, for n = 1,000 and n = 1,000,000.

2. **An array that shrinks.** Write `ShrinkingArray`, a subclass of `DynamicArray` that halves its capacity when only a quarter of it is in use.

    **It should change:** only `remove_at` / `RemoveAt`; the rest is inherited.\
    **Think about it:** why isn't it a good idea to shrink it as soon as it's half full? Think about what happens if someone adds and removes an element over and over right at that edge.

## 8.5 Invariants: the Fraction ADT

1. **Subtract and divide.** Write `subtract(a, b)` / `Subtract(a, b)` and `divide(a, b)` / `Divide(a, b)` using only the public operations of `Fraction`.

    **They take:** two fractions.\
    **They return:** a new fraction, simplified.\
    **Errors:** dividing by a fraction equal to 0 raises an exception.\
    **Example:** 1/2 − 1/3 = 1/6; 1/2 ÷ 1/4 = 2/1.\
    **Hint:** subtracting is adding the opposite, and dividing is multiplying by the fraction flipped over.

2. **The harmonic series, exactly.** Write `harmonic(n)` / `Harmonic(n)`.

    **Takes:** an integer n ≥ 1.\
    **Returns:** the sum 1/1 + 1/2 + … + 1/n as an exact fraction.\
    **Example:** for n = 4 it returns 25/12.\
    **Watch out, in C#:** the denominators grow very fast. With `long`, the result is exact up to n = 43, and from n = 44 on it throws `OverflowException`.

## 8.6 The ADTs in your language

1. **An adapter.** Write `SequenceView`, which inherits from `Sequence` (Python) / `ReadOnlyListView<T>`, which implements `IReadOnlyList<T>` (C#): an adapter that wraps any implementation of `ListADT` / `IListAdt<T>` so that it works with the language's tools.

    **Created with:** a list that honors the ADT.\
    **It should allow:** `len(view)`, `view[i]`, walking it with `for`, and asking `x in view` (Python) / `view.Count`, `view[i]`, walking it with `foreach`, and using LINQ, like `view.Contains(x)` (C#).\
    **Hint:** you only need to translate two or three operations; `Sequence` (Python) / the interface and LINQ (C#) provide the rest.

## 8.7 End-of-chapter challenges

1. **Polynomials.** Write the ADT `Polynomial`.

    **Created with:** the list of coefficients, from the constant term up: \[1, 0, 3\] is 1 + 3x². Internally it doesn't keep trailing zeros.\
    **It should have:** `degree` / `Degree`; `evaluate(x)` / `Evaluate(x)`, using Horner's rule; addition, multiplication, and equality.\
    **Example:** 1 + 3x² has degree 2 and is worth 13 at x = 2. Adding x to it gives 1 + x + 3x².

2. **Time of day.** Write the ADT `ClockTime`, from 00:00 to 23:59.

    **Created with:** the hours and the minutes.\
    **It should have:** `hours` / `Hours`, `minutes` / `Minutes`, and `add_minutes(amount)` / `AddMinutes(amount)`, which returns a new time and wraps around at midnight. Converted to a string, it looks like `HH:MM`.\
    **Example:** 23:50 plus 20 minutes gives `00:10`.\
    **Hint:** internally it stores a single number, the minutes since midnight, even though outside it shows hours and minutes. That's the beauty of encapsulation.
