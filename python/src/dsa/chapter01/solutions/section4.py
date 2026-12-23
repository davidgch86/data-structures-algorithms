"""Section 1.4: the built-in collections."""


def most_frequent(words: list[str]) -> str:
    if not words:
        raise ValueError("words must not be empty")
    counts: dict[str, int] = {}
    for word in words:
        counts[word] = counts.get(word, 0) + 1
    best = words[0]
    for word in words:  # first word wins a tie
        if counts[word] > counts[best]:
            best = word
    return best


def dedupe_keep_order[T](items: list[T]) -> list[T]:
    seen: set[T] = set()
    result: list[T] = []
    for item in items:
        if item not in seen:
            seen.add(item)
            result.append(item)
    return result


def invert[K, V](mapping: dict[K, V]) -> dict[V, list[K]]:
    result: dict[V, list[K]] = {}
    for key, value in mapping.items():
        result.setdefault(value, []).append(key)
    return result
