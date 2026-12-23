"""Section 1.6: iterators and generators."""

from collections.abc import Iterable, Iterator


def squares(limit: int) -> Iterator[int]:
    i = 1
    while i * i <= limit:
        yield i * i
        i += 1


def chunked[T](
    items: Iterable[T], size: int
) -> Iterator[list[T]]:
    if size <= 0:
        raise ValueError("size must be positive")
    chunk: list[T] = []
    for item in items:
        chunk.append(item)
        if len(chunk) == size:
            yield chunk
            chunk = []
    if chunk:
        yield chunk
