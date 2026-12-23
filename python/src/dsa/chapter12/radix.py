"""Radix sort: sort non-negative integers digit by digit,
without comparing them.
"""

from collections import deque


def radix_sort(items: list[int]) -> int:
    """Least significant digit first, with ten queues. Returns
    the number of passes.
    """
    if any(value < 0 for value in items):
        raise ValueError(
            "radix_sort only sorts non-negative integers"
        )
    largest = max(items, default=0)
    place = 1
    passes = 0
    while largest // place > 0:
        buckets: list[deque[int]] = [deque() for _ in range(10)]
        for value in items:
            # queues keep the previous order
            buckets[value // place % 10].append(value)
        items[:] = [
            value for bucket in buckets for value in bucket
        ]
        place *= 10
        passes += 1
    return passes
