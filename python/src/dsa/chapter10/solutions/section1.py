"""Section 10.1: the stack."""

from dsa.chapter10.stacks import LinkedStack


def reverse_text(text: str) -> str:
    """Push every letter, then pop them all: they come out
    backwards.
    """
    letters: LinkedStack[str] = LinkedStack()
    for ch in text:
        letters.push(ch)
    result = []
    while not letters.is_empty():
        result.append(letters.pop())
    return "".join(result)


def to_binary(n: int) -> str:
    """Binary digits of n using a stack for the remainders."""
    if n < 0:
        raise ValueError("n cannot be negative")
    if n == 0:
        return "0"
    digits: LinkedStack[int] = LinkedStack()
    while n > 0:
        digits.push(n % 2)
        n //= 2
    result = []
    while not digits.is_empty():
        result.append(str(digits.pop()))
    return "".join(result)
