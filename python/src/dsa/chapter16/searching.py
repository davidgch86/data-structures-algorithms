"""Finding a pattern in a text: the naive way and Knuth-Morris-
Pratt.
"""


def naive_search(text: str, pattern: str) -> list[int]:
    """Try every starting position and compare letter by letter.
    O(n · m) in the worst case.
    """
    n, m = len(text), len(pattern)
    matches = []
    for start in range(n - m + 1):
        k = 0
        while k < m and text[start + k] == pattern[k]:
            k += 1
        if k == m:
            matches.append(start)
    return matches


def prefix_table(pattern: str) -> list[int]:
    """table[i] = length of the longest proper prefix of
    pattern[:i + 1] that is also its suffix.
    """
    table = [0] * len(pattern)
    # length of the current border
    k = 0
    for i in range(1, len(pattern)):
        while k > 0 and pattern[i] != pattern[k]:
            # fall back to a shorter border
            k = table[k - 1]
        if pattern[i] == pattern[k]:
            k += 1
        table[i] = k
    return table


def kmp_search(text: str, pattern: str) -> list[int]:
    """Knuth-Morris-Pratt: never moves backwards in the text.
    O(n + m).
    """
    if not pattern:
        return list(range(len(text) + 1))
    table = prefix_table(pattern)
    matches = []
    # letters of pattern matched so far
    k = 0
    for i, ch in enumerate(text):
        while k > 0 and ch != pattern[k]:
            # keep what we already know matches
            k = table[k - 1]
        if ch == pattern[k]:
            k += 1
        if k == len(pattern):
            matches.append(i - k + 1)
            k = table[k - 1]
    return matches
