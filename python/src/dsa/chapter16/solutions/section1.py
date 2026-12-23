"""Section 16.1: strings and the naive search."""

import unicodedata


def count_overlapping(text: str, pattern: str) -> int:
    """Occurrences of pattern, overlaps included: 'aaa' has two
    'aa'.
    """
    return sum(
        1
        for i in range(len(text) - len(pattern) + 1)
        if text.startswith(pattern, i)
    )


def is_palindrome(phrase: str) -> bool:
    """Ignoring case, spaces, punctuation and accents: 'Anita
    lava la tina' is one.
    """
    # 'á' becomes 'a' + a separate accent mark
    plain = unicodedata.normalize("NFD", phrase)
    letters = [ch.lower() for ch in plain if ch.isalnum()]
    return letters == letters[::-1]
