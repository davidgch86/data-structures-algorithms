"""Section 8.3: static and dynamic implementations."""

from dsa.chapter08.fixed_list import FixedList


class InsertableFixedList[T](FixedList[T]):
    def insert(self, index: int, item: T) -> None:
        """Put item at index; the ones from index on move one
        place right. O(n).
        """
        if not 0 <= index <= self._size:
            raise IndexError(
                f"index {index} out of range for size "
                f"{self._size}"
            )
        if self.is_full():
            raise OverflowError("the list is full")
        for i in range(self._size, index, -1):
            self._items[i] = self._items[i - 1]
        self._items[index] = item
        self._size += 1
