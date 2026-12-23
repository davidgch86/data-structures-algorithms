"""Section 12.6: sorting without comparing."""


def counting_sort(
    items: list[int], max_value: int
) -> list[int]:
    """Count how often each value in 0..max_value appears, then
    write them in order. O(n + k).
    """
    if any(not 0 <= value <= max_value for value in items):
        raise ValueError(
            f"every value must be between 0 and {max_value}"
        )
    counts = [0] * (max_value + 1)
    for value in items:
        counts[value] += 1
    return [
        value
        for value, count in enumerate(counts)
        for _ in range(count)
    ]


def radix_sort_words(words: list[str]) -> list[str]:
    """LSD radix sort for lowercase words of the same length,
    one letter at a time from the end.
    """
    if not words:
        return []
    length = len(words[0])
    if any(
        len(word) != length
        or any(not "a" <= letter <= "z" for letter in word)
        for word in words
    ):
        raise ValueError(
            "all words must use only a to z and have the same "
            "length"
        )
    for position in range(length - 1, -1, -1):
        buckets: list[list[str]] = [[] for _ in range(26)]
        for word in words:
            buckets[ord(word[position]) - ord("a")].append(word)
        words = [word for bucket in buckets for word in bucket]
    return words
