"""Section 12.7: choosing a sort and using your language's
tools.
"""

import heapq
from collections import Counter


def top_k_frequent(words: list[str], k: int) -> list[str]:
    """The k most frequent words; ties in alphabetical order."""
    counts = Counter(words)
    return heapq.nsmallest(
        k, counts, key=lambda word: (-counts[word], word)
    )


def schedule(tasks: list[tuple[str, int]]) -> list[str]:
    """Order of service for (name, priority) pairs using heapq;
    larger priority first.
    """
    heap = [
        (-priority, i, name)
        for i, (name, priority) in enumerate(tasks)
    ]
    heapq.heapify(heap)
    return [heapq.heappop(heap)[2] for _ in range(len(heap))]
