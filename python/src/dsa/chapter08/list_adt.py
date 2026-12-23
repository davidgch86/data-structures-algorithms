"""The list ADT: what a list promises, written as a Protocol."""

from typing import Protocol


class ListADT[T](Protocol):
    def size(self) -> int:
        """How many items the list holds."""
        ...

    def is_empty(self) -> bool:
        """True if the list holds no items."""
        ...

    def get(self, index: int) -> T:
        """The item at index. Precondition: 0 <= index <
        size()."""
        ...

    def add(self, item: T) -> None:
        """Put item at the end. Postcondition: size() grows by
        one.
        """
        ...

    def remove_at(self, index: int) -> T:
        """Take out and return the item at index; the ones after
        it move one place left.
        """
        ...
