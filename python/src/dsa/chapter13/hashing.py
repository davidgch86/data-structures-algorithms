"""Hash functions and two hash tables: separate chaining and
linear probing.
"""

from collections.abc import Hashable


def polynomial_hash(text: str, buckets: int) -> int:
    """h = c0·31^(k-1) + c1·31^(k-2) + ... + c(k-1), reduced
    modulo the number of buckets.
    """
    h = 0
    for ch in text:
        # Horner's rule keeps the number small
        h = (h * 31 + ord(ch)) % buckets
    return h


class HashTable[K: Hashable, V]:
    """Separate chaining: every bucket is a small list of (key,
    value) pairs.
    """

    def __init__(self, capacity: int = 8) -> None:
        self._buckets: list[list[tuple[K, V]]] = [
            [] for _ in range(capacity)
        ]
        self._size = 0

    def _bucket(self, key: K) -> list[tuple[K, V]]:
        return self._buckets[hash(key) % len(self._buckets)]

    # O(1) on average
    def put(self, key: K, value: V) -> None:
        bucket = self._bucket(key)
        for i, (k, _) in enumerate(bucket):
            if k == key:
                # the key exists: replace its value
                bucket[i] = (key, value)
                return
        bucket.append((key, value))
        self._size += 1
        if self.load_factor() > 0.75:
            self._resize(2 * len(self._buckets))

    # O(1) on average
    def get(self, key: K) -> V:
        for k, v in self._bucket(key):
            if k == key:
                return v
        raise KeyError(key)

    def remove(self, key: K) -> None:
        bucket = self._bucket(key)
        for i, (k, _) in enumerate(bucket):
            if k == key:
                del bucket[i]
                self._size -= 1
                return
        raise KeyError(key)

    def contains(self, key: K) -> bool:
        return any(k == key for k, _ in self._bucket(key))

    def size(self) -> int:
        return self._size

    def keys(self) -> list[K]:
        return [
            k for bucket in self._buckets for k, _ in bucket
        ]

    def load_factor(self) -> float:
        return self._size / len(self._buckets)

    def _resize(self, capacity: int) -> None:
        old = [
            pair for bucket in self._buckets for pair in bucket
        ]
        # every key gets a new bucket
        self._buckets = [[] for _ in range(capacity)]
        for key, value in old:
            self._bucket(key).append((key, value))


class LinearProbingTable[K: Hashable, V]:
    """Open addressing: one pair per slot; on a collision, try
    the next slot.
    """

    def __init__(self, capacity: int = 8) -> None:
        self._slots: list[tuple[K, V] | None] = [
            None
        ] * capacity
        self._size = 0
        # extra slots visited, to measure clustering
        self.probes = 0

    def _find(self, key: K) -> int:
        """Index of key's slot, or of the empty slot where it
        would go.
        """
        i = hash(key) % len(self._slots)
        slot = self._slots[i]
        while slot is not None and slot[0] != key:
            # wrap around at the end
            i = (i + 1) % len(self._slots)
            slot = self._slots[i]
            self.probes += 1
        return i

    def put(self, key: K, value: V) -> None:
        i = self._find(key)
        if self._slots[i] is None:
            self._size += 1
        self._slots[i] = (key, value)
        # keep at least half of the slots empty
        if self._size > len(self._slots) // 2:
            old = [
                slot for slot in self._slots if slot is not None
            ]
            self._slots = [None] * (2 * len(self._slots))
            for k, v in old:
                self._slots[self._find(k)] = (k, v)

    def get(self, key: K) -> V:
        slot = self._slots[self._find(key)]
        if slot is None:
            raise KeyError(key)
        return slot[1]

    def contains(self, key: K) -> bool:
        return self._slots[self._find(key)] is not None

    def size(self) -> int:
        return self._size
