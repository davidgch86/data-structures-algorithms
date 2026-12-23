"""Section 13.6: dictionaries and sets in your language."""

from collections import defaultdict


def group_anagrams(words: list[str]) -> list[list[str]]:
    """Words with the same letters share a key: their sorted
    letters.
    """
    groups: defaultdict[str, list[str]] = defaultdict(list)
    for word in words:
        groups["".join(sorted(word))].append(word)
    return list(groups.values())


def common_members(
    first: list[str], second: list[str]
) -> set[str]:
    """Members in both lists, with a set intersection: O(n + m)
    instead of O(n · m).
    """
    return set(first) & set(second)
