"""Section 16.4: Huffman coding."""

from collections import Counter


def average_bits(text: str, codes: dict[str, str]) -> float:
    """Average code length per symbol, weighted by how often
    each symbol appears.
    """
    counts = Counter(text)
    return sum(counts[s] * len(codes[s]) for s in counts) / len(
        text
    )


def is_prefix_free(codes: dict[str, str]) -> bool:
    """No code is the beginning of another: the condition that
    makes decoding unambiguous.
    """
    words = sorted(codes.values())
    return all(
        not words[i + 1].startswith(words[i])
        for i in range(len(words) - 1)
    )
