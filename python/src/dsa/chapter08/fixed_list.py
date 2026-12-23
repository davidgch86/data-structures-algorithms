"""A static implementation of the list ADT: an array with a
fixed capacity.
"""


class FixedList[T]:
    def __init__(self, capacity: int) -> None:
        if capacity <= 0:
            raise ValueError("capacity must be positive")
        # reserved once, never grows
        self._items: list[T | None] = [None] * capacity
        self._size = 0

    def size(self) -> int:
        return self._size

    def is_empty(self) -> bool:
        return self._size == 0

    def is_full(self) -> bool:
        return self._size == len(self._items)

    def get(self, index: int) -> T:
        self._check_index(index)
        item = self._items[index]
        assert item is not None
        return item

    def add(self, item: T) -> None:  # O(1)
        if self.is_full():
            raise OverflowError("the list is full")
        self._items[self._size] = item
        self._size += 1

    # O(n): the rest moves left
    def remove_at(self, index: int) -> T:
        item = self.get(index)
        for i in range(index, self._size - 1):
            self._items[i] = self._items[i + 1]
        self._size -= 1
        # do not keep a reference to it
        self._items[self._size] = None
        return item

    def _check_index(self, index: int) -> None:
        if not 0 <= index < self._size:
            raise IndexError(
                f"index {index} out of range for size "
                f"{self._size}"
            )
