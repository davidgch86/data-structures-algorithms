"""The stack ADT and two implementations: a fixed array and
linked nodes.
"""

from dataclasses import dataclass
from typing import Protocol


class Stack[T](Protocol):
    def push(self, item: T) -> None: ...
    def pop(self) -> T: ...
    def peek(self) -> T: ...
    def is_empty(self) -> bool: ...
    def size(self) -> int: ...


class ArrayStack[T]:
    """Static stack: the top is the last used slot of a fixed
    array.
    """

    def __init__(self, capacity: int) -> None:
        self._items: list[T | None] = [None] * capacity
        # number of items = next free slot
        self._top = 0

    def push(self, item: T) -> None:  # O(1)
        if self._top == len(self._items):
            raise OverflowError("the stack is full")
        self._items[self._top] = item
        self._top += 1

    def pop(self) -> T:  # O(1)
        item = self.peek()
        self._top -= 1
        self._items[self._top] = None
        return item

    def peek(self) -> T:  # O(1)
        if self._top == 0:
            raise IndexError("the stack is empty")
        item = self._items[self._top - 1]
        assert item is not None
        return item

    def is_empty(self) -> bool:
        return self._top == 0

    def is_full(self) -> bool:
        return self._top == len(self._items)

    def size(self) -> int:
        return self._top


@dataclass
class StackNode[T]:
    value: T
    below: "StackNode[T] | None"


class LinkedStack[T]:
    """Dynamic stack: each node points to the one below it; the
    top is the head.
    """

    def __init__(self) -> None:
        self._top: StackNode[T] | None = None
        self._size = 0

    def push(self, item: T) -> None:  # O(1)
        self._top = StackNode(item, self._top)
        self._size += 1

    def pop(self) -> T:  # O(1)
        if self._top is None:
            raise IndexError("the stack is empty")
        item = self._top.value
        self._top = self._top.below
        self._size -= 1
        return item

    def peek(self) -> T:
        if self._top is None:
            raise IndexError("the stack is empty")
        return self._top.value

    def is_empty(self) -> bool:
        return self._top is None

    def size(self) -> int:
        return self._size
