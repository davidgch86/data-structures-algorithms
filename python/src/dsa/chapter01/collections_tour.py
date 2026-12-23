"""The built-in collections: list, dict and set (section
1.4)."""


def word_frequencies(text: str) -> dict[str, int]:
    counts: dict[str, int] = {}
    for word in text.lower().split():
        counts[word] = counts.get(word, 0) + 1
    return counts


def unique_sorted(items: list[str]) -> list[str]:
    return sorted(set(items))
