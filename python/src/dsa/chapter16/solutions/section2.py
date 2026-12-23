"""Section 16.2: Knuth-Morris-Pratt."""

from dsa.chapter16.searching import prefix_table


def shortest_period(text: str) -> int:
    """Length of the shortest piece that, repeated, builds text
    ('abcabcabc' -> 3).
    """
    if not text:
        return 0
    border = prefix_table(text)[-1]
    period = len(text) - border
    return period if len(text) % period == 0 else len(text)


def longest_border(text: str) -> str:
    """Longest proper prefix that is also a suffix ('abacaba' ->
    'aba').
    """
    return text[: prefix_table(text)[-1]] if text else ""
