"""Iterators and generators (section 1.6)."""

from collections.abc import Iterator


def even_numbers(limit: int) -> Iterator[int]:
    n = 0
    while n <= limit:
        yield n
        n += 2
