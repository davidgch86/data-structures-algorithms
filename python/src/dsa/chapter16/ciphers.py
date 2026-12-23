"""Classical ciphers: Caesar and Vigenère. Fun to learn from,
never safe to use.
"""

ALPHABET = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"


def _shift_letter(ch: str, shift: int) -> str:
    """Move a letter shift places around the alphabet; anything
    else stays the same.
    """
    upper = ch.upper()
    if upper not in ALPHABET:
        return ch
    moved = ALPHABET[(ALPHABET.index(upper) + shift) % 26]
    return moved if ch.isupper() else moved.lower()


def caesar(text: str, shift: int) -> str:
    """Every letter moves the same number of places. Decrypt
    with -shift.
    """
    return "".join(_shift_letter(ch, shift) for ch in text)


def vigenere(text: str, key: str, decrypt: bool = False) -> str:
    """Each letter moves by the next letter of the key (A = 0, B
    = 1, ...), repeating the key.
    """
    key = key.upper()
    if not key or any(k not in ALPHABET for k in key):
        raise ValueError("the key must use only A to Z")
    shifts = [ALPHABET.index(k) for k in key]
    sign = -1 if decrypt else 1
    result = []
    # only letters use up the key
    i = 0
    for ch in text:
        if ch.upper() in ALPHABET:
            result.append(
                _shift_letter(
                    ch, sign * shifts[i % len(shifts)]
                )
            )
            i += 1
        else:
            result.append(ch)
    return "".join(result)
