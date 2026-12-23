"""Section 13.5: open addressing."""

from collections.abc import Hashable

from dsa.chapter13.hashing import LinearProbingTable


class RemovableProbingTable[K: Hashable, V](
    LinearProbingTable[K, V]
):
    """Linear probing with removal: empty the slot, then re-
    insert the rest of its cluster.
    """

    def remove(self, key: K) -> None:
        i = self._find(key)
        if self._slots[i] is None:
            raise KeyError(key)
        self._slots[i] = None
        self._size -= 1
        i = (i + 1) % len(self._slots)
        # items after the hole may need to move back
        while (slot := self._slots[i]) is not None:
            self._slots[i] = None
            self._slots[self._find(slot[0])] = slot
            i = (i + 1) % len(self._slots)


def average_probes(keys: list[int], capacity: int) -> float:
    """Average extra slots visited per insertion of keys into a
    fresh probing table.
    """
    table: LinearProbingTable[int, int] = LinearProbingTable(
        capacity
    )
    for key in keys:
        table.put(key, key)
    return table.probes / len(keys) if keys else 0.0
