"""Section 16.5: classical ciphers."""

from collections import Counter

from dsa.chapter16.ciphers import ALPHABET, caesar


def rot13(text: str) -> str:
    """Caesar with shift 13: applying it twice gives the
    original back.
    """
    return caesar(text, 13)


def letter_frequencies(text: str) -> dict[str, float]:
    """Share of each letter A-Z among the letters of text."""
    letters = [ch for ch in text.upper() if ch in ALPHABET]
    counts = Counter(letters)
    return (
        {
            letter: counts[letter] / len(letters)
            for letter in ALPHABET
        }
        if letters
        else {}
    )
