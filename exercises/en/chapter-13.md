# Chapter 13: Searching and Hash Tables — exercises

Each section of the chapter has its own practice exercises. Try to solve them before you look at the solution.

Solutions:

- Python: [`python/src/dsa/chapter13/solutions/`](../../python/src/dsa/chapter13/solutions/)
- C#: [`csharp/src/Chapter13/Solutions/`](../../csharp/src/Chapter13/Solutions/)

## 13.1 Sequential search

1. **Every occurrence.** Write `find_all(items, target)` / `FindAll(items, target)`.

    **Takes:** a list and a value.\
    **Returns:** a list with every position where the value appears; empty if it doesn't appear.\
    **Example:** in \[4, 7, 4, 1, 4\], 4 is at \[0, 2, 4\].

2. **Sentinel search.** Sentinel search adds the value you're looking for at the end of the list; that way the loop always finds it and doesn't need to ask at each step whether the list has run out. Write `sentinel_search(items, target)` / `SentinelSearch(items, target)`.

    **Takes:** a list and a value.\
    **Returns:** the position of the first occurrence, or −1 if it isn't there.\
    **Rule:** when it finishes, the list must be as it was.\
    **Example:** in \[4, 7, 1\], 1 is at position 2 and 9 gives −1.\
    **Hint:** if the loop stopped at the last slot, did it find the value or did it find the sentinel?

## 13.2 Binary search

1. **Count without walking.** Write `count_occurrences(items, target)` / `CountOccurrences(items, target)`.

    **Takes:** a sorted list and a value.\
    **Returns:** how many times the value appears.\
    **Rule:** O(log n), using `lower_bound` / `LowerBound` twice.\
    **Example:** in \[1, 2, 2, 2, 5, 7\], 2 appears 3 times; in \[1, 3\], 0.\
    **Hint:** where does the value start, and where would the next one start?

2. **Search for an answer.** Binary search also works to search for an **answer**, not just an element. Write `integer_sqrt(n)` / `IntegerSqrt(n)`.

    **Takes:** an integer n ≥ 0.\
    **Returns:** the largest integer r with r · r ≤ n.\
    **Rule:** binary search between 0 and n, without using the library's square root.\
    **Example:** 30 returns 5; 36 returns 6; 0 returns 0.

## 13.3 Hash functions

1. **How many in each bucket?** Write `bucket_counts(keys, buckets)` / `BucketCounts(keys, buckets)` with this section's polynomial hash function.

    **Takes:** a list of string keys and how many buckets there are.\
    **Returns:** a list with how many keys land in each bucket.\
    **Example:** with Ana, Luis, Sofía, Pedro, Marta, José, and Elena in 4 buckets it returns \[2, 1, 1, 3\].\
    **To try:** use the names of your classmates or your family. Are the buckets even?

2. **The first collision.** Write `first_collision(keys, buckets)` / `FirstCollision(keys, buckets)`.

    **Takes:** the same as the previous exercise.\
    **Returns:** the first two keys that land in the same bucket, or `None` / `null` if none collide.\
    **Example:** with the same names and 4 buckets it returns Ana and Pedro.

## 13.4 A hash table with chaining

1. **Word frequency.** Write `word_frequencies(text)` / `WordFrequencies(text)` using this section's `HashTable`.

    **Takes:** a string with words separated by spaces.\
    **Returns:** a `HashTable` with each word and how many times it appears.\
    **Example:** in `"the sun and the sea and the sky"`, `the` appears 3 times, `and` 2, and `sun` 1.

2. **Spend the gift card.** You have a gift card and you want to spend all of it on exactly two products. Write `two_sum(numbers, target)` / `TwoSum(numbers, target)`.

    **Takes:** the prices and the amount on the card.\
    **Returns:** the positions of two prices that add up to the amount, or `None` / `null` if there aren't any.\
    **Rule:** a single pass, O(n) on average.\
    **Example:** with \[250, 400, 125, 600, 375\] and 1000 it returns (1, 3).\
    **Hint:** for each price, ask the table whether you've already seen the one that completes it.

## 13.5 Open addressing

1. **Delete without breaking the search.** Write the subclass `RemovableProbingTable`, which adds `remove(key)` / `Remove(key)` to this section's table.

    **Takes:** the key to delete. If it isn't there, it raises an exception.\
    **Rule:** after emptying the slot, take out and reinsert the elements that follow in the cluster, up to the next empty slot.\
    **Think about it:** what would happen to searches if you only emptied the slot?

2. **Measure the probes.** Write `average_probes(keys, capacity)` / `AverageProbes(keys, capacity)`.

    **Takes:** a list of integer keys and the capacity of a new table.\
    **Returns:** how many extra slots were visited, on average, for each insertion.\
    **Example:** with capacity 20, the keys 0 to 9 give 0.0; the keys 0, 20, 40, …, 180, which all land in the same slot, give 4.5.

## 13.6 Dictionaries and sets in your language

1. **The same tiles.** In a letter-tile game, "stop," "pots," and "tops" are made with the same tiles. Write `group_anagrams(words)` / `GroupAnagrams(words)`.

    **Takes:** a list of words.\
    **Returns:** a list of groups, each with the words that share tiles, in the order they appeared.\
    **Example:** with `stop`, `rat`, `pots`, `tar`, `tops`, and `sun` it returns \[`stop`, `pots`, `tops`\], \[`rat`, `tar`\], and \[`sun`\].\
    **Hint:** sort the letters of each word and use the result as the key.

2. **What they have in common.** Write `common_members(first, second)` / `CommonMembers(first, second)` with sets.

    **Takes:** two lists of names.\
    **Returns:** the set of those that are in both.\
    **Example:** Ana, Luis, Sofía and Sofía, Pedro, Ana have Ana and Sofía in common.\
    **Think about it:** why is it O(n + m) and not O(n · m)?

## 13.7 End-of-chapter challenges

1. **The desk.** Only a few documents fit on your desk: when a new one arrives and there's no room, you put away the one you haven't touched for the longest. Write `LRUCache` / `LruCache`, an **LRU** (*least recently used*) cache with a fixed capacity.

    **It should have:** `get(key)` / `Get(key)`, which returns the value or `None` / `null` and counts as touching it, and `put(key, value)` / `Put(key, value)`, which adds or replaces and, if needed, drops the most forgotten one.\
    **Rule:** both operations in O(1).\
    **Example:** with capacity 2 you store `a` and `b`; you read `a`; when you store `c`, `b` is dropped, because `a` was touched more recently.\
    **Hint:** a dictionary plus a doubly linked list (chapter 9).

2. **Seats together.** You're given, out of order, the numbers of the free seats in a row, and you want to seat the largest possible group without splitting it up. Write `longest_consecutive(numbers)` / `LongestConsecutive(numbers)`.

    **Takes:** the seat numbers, in no order.\
    **Returns:** how many consecutive seats there are in the longest stretch.\
    **Rule:** O(n); don't sort the list.\
    **Example:** with \[58, 12, 60, 11, 59, 13, 57, 30\] it returns 4, from 57 to 60.\
    **Hint:** with a set, how do you know whether a number is the start of a stretch?

3. **Days that cancel out.** A list has each day's gains and losses. Write `has_zero_sum_slice(numbers)` / `HasZeroSumSlice(numbers)`.

    **Takes:** the list of gains (positive) and losses (negative).\
    **Returns:** `True` / `true` if there's some period of consecutive days where what was gained and what was lost cancel out exactly.\
    **Example:** in \[5, 3, −7, 4, 2\] there is, because 3 − 7 + 4 = 0; in \[1, 2, 3\], there isn't.\
    **Hint:** compare the running sums. What does it mean if one repeats?
