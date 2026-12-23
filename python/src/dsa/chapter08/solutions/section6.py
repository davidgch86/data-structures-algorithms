"""Section 8.6: ADTs in the standard library."""

from collections.abc import Sequence
from typing import overload

from dsa.chapter08.list_adt import ListADT


class SequenceView[T](Sequence[T]):
    """Wraps any ListADT so it works with len, indexing, for,
    in, index and count.
    """

    def __init__(self, items: ListADT[T]) -> None:
        self._items = items

    def __len__(self) -> int:
        return self._items.size()

    @overload
    def __getitem__(self, index: int) -> T: ...

    @overload
    def __getitem__(self, index: slice) -> Sequence[T]: ...

    def __getitem__(
        self, index: int | slice
    ) -> T | Sequence[T]:
        if isinstance(index, slice):
            return [
                self[i]
                for i in range(*index.indices(len(self)))
            ]
        if index < 0:
            index += len(self)
        if not 0 <= index < len(self):
            raise IndexError(index)
        return self._items.get(index)
