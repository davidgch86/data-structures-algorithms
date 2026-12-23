"""Section 8.4: the cost of growing."""

from dsa.chapter08.dynamic_array import DynamicArray


def copies_growing_by_one(n: int) -> int:
    """Copies needed to add n items if the array grows by ONE
    slot each time it fills.
    """
    # 0 + 1 + 2 + ... + (n - 1)
    return sum(range(n))


class ShrinkingArray[T](DynamicArray[T]):
    """Halves its capacity when it is only a quarter full, so
    memory follows the size.
    """

    def remove_at(self, index: int) -> T:
        item = super().remove_at(index)
        if 0 < self._size <= self.capacity() // 4:
            self._grow(self.capacity() // 2)
        return item
