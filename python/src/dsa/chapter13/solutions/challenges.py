"""Chapter 13 challenges."""

from collections import OrderedDict


class LRUCache:
    """Keeps the most recently used entries; when full, forgets
    the least recently used.
    """

    def __init__(self, capacity: int) -> None:
        if capacity < 1:
            raise ValueError("capacity must be at least 1")
        self._capacity = capacity
        self._entries: OrderedDict[str, str] = OrderedDict()

    def get(self, key: str) -> str | None:
        if key not in self._entries:
            return None
        # now it is the most recent
        self._entries.move_to_end(key)
        return self._entries[key]

    def put(self, key: str, value: str) -> None:
        self._entries[key] = value
        self._entries.move_to_end(key)
        if len(self._entries) > self._capacity:
            # the oldest is at the front
            self._entries.popitem(last=False)


def longest_consecutive(numbers: list[int]) -> int:
    """Length of the longest run of consecutive integers, in any
    order: O(n) with a set.
    """
    values = set(numbers)
    best = 0
    for value in values:
        # value starts a run
        if value - 1 not in values:
            length = 1
            while value + length in values:
                length += 1
            best = max(best, length)
    return best


def has_zero_sum_slice(numbers: list[int]) -> bool:
    """True if some contiguous slice adds up to 0: two equal
    prefix sums mean exactly that.
    """
    seen = {0}
    total = 0
    for value in numbers:
        total += value
        if total in seen:
            return True
        seen.add(total)
    return False
