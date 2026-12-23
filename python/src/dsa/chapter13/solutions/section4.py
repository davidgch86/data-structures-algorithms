"""Section 13.4: hash tables with separate chaining."""

from dsa.chapter13.hashing import HashTable


def word_frequencies(text: str) -> HashTable[str, int]:
    counts: HashTable[str, int] = HashTable()
    for word in text.lower().split():
        counts.put(
            word,
            counts.get(word) + 1
            if counts.contains(word)
            else 1,
        )
    return counts


def two_sum(
    numbers: list[int], target: int
) -> tuple[int, int] | None:
    """Indexes of two numbers that add up to target, in one
    pass: O(n) on average.
    """
    # value -> index
    seen: HashTable[int, int] = HashTable()
    for i, value in enumerate(numbers):
        if seen.contains(target - value):
            return seen.get(target - value), i
        seen.put(value, i)
    return None
