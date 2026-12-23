"""Chapter 16 challenges."""

from dsa.chapter16.ciphers import caesar
from dsa.chapter16.searching import kmp_search
from dsa.chapter16.solutions.section5 import letter_frequencies

# letters from most to least common
SPANISH = "EAOSRNIDLCTUMPBGVYQHFZJÑXKW"


def break_caesar(secret: str) -> int:
    """Guess the shift: try all 26 and keep the one whose
    letters look most like Spanish.
    """

    def score(shift: int) -> float:
        freqs = letter_frequencies(caesar(secret, -shift))
        # E, A, O, S, R, N
        return sum(
            freqs.get(letter, 0) for letter in SPANISH[:6]
        )

    return max(range(26), key=score)


def is_rotation(a: str, b: str) -> bool:
    """b is a rotation of a ('lavida' / 'idalav') if it appears
    inside a + a.
    """
    return len(a) == len(b) and bool(kmp_search(a + a, b))


def rabin_karp(
    text: str,
    pattern: str,
    base: int = 256,
    mod: int = 1_000_000_007,
) -> list[int]:
    """Compare hashes of windows; the window's hash is updated
    in O(1) as it slides.
    """
    n, m = len(text), len(pattern)
    if m > n:
        return []
    # weight of the letter that leaves
    high = pow(base, m - 1, mod)
    target = window = 0
    for i in range(m):
        target = (target * base + ord(pattern[i])) % mod
        window = (window * base + ord(text[i])) % mod
    matches = []
    for start in range(n - m + 1):
        # confirm: hashes can collide
        if (
            window == target
            and text[start : start + m] == pattern
        ):
            matches.append(start)
        if start + m < n:
            window = (
                (window - ord(text[start]) * high) * base
                + ord(text[start + m])
            ) % mod
    return matches
