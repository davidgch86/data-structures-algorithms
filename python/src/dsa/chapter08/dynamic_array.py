"""A dynamic implementation of the list ADT: an array that
doubles when it fills up.
"""


class DynamicArray[T]:
    def __init__(self) -> None:
        # capacity 1 to start
        self._items: list[T | None] = [None]
        self._size = 0
        # items copied so far, to measure the cost
        self.copies = 0

    def size(self) -> int:
        return self._size

    def is_empty(self) -> bool:
        return self._size == 0

    def capacity(self) -> int:
        return len(self._items)

    def get(self, index: int) -> T:
        if not 0 <= index < self._size:
            raise IndexError(
                f"index {index} out of range for size "
                f"{self._size}"
            )
        item = self._items[index]
        assert item is not None
        return item

    # O(1) amortized
    def add(self, item: T) -> None:
        if self._size == len(self._items):
            # full: double the capacity
            self._grow(2 * len(self._items))
        self._items[self._size] = item
        self._size += 1

    def remove_at(self, index: int) -> T:  # O(n)
        item = self.get(index)
        for i in range(index, self._size - 1):
            self._items[i] = self._items[i + 1]
        self._size -= 1
        self._items[self._size] = None
        return item

    # O(n): copy everything
    def _grow(self, new_capacity: int) -> None:
        bigger: list[T | None] = [None] * new_capacity
        for i in range(self._size):
            bigger[i] = self._items[i]
            self.copies += 1
        self._items = bigger
