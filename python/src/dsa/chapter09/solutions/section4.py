"""Section 9.4: doubly linked list."""

from collections.abc import Iterable, Iterator

from ..doubly_linked_list import DoublyLinkedList, DoublyNode


class BrowserHistory:
    """Exercise 9.4.1: browser history with back and forward."""

    def __init__(self, home: str) -> None:
        self._current = DoublyNode(home)

    @property
    def current(self) -> str:
        return self._current.data

    def visit(self, url: str) -> None:
        new_page = DoublyNode(url, self._current, None)
        # visiting drops the "forward" pages
        self._current.next = new_page
        self._current = new_page

    def back(self) -> str:
        if self._current.prev is not None:
            self._current = self._current.prev
        return self._current.data

    def forward(self) -> str:
        if self._current.next is not None:
            self._current = self._current.next
        return self._current.data


class SentinelDoublyLinkedList[T]:
    """Exercise 9.4.2: doubly linked list with a sentinel node.
    No edge cases.
    """

    def __init__(self, items: Iterable[T] = ()) -> None:
        self._sentinel: DoublyNode[T | None] = DoublyNode(None)
        self._sentinel.prev = self._sentinel.next = (
            self._sentinel
        )
        self._count = 0
        for item in items:
            self.add_last(item)

    def __len__(self) -> int:
        return self._count

    def __iter__(self) -> Iterator[T]:
        current = self._sentinel.next
        while current is not self._sentinel:
            assert current is not None
            yield current.data  # type: ignore[misc]
            current = current.next

    def _insert_after(
        self, node: DoublyNode[T | None], item: T
    ) -> None:
        new_node: DoublyNode[T | None] = DoublyNode(
            item, node, node.next
        )
        assert node.next is not None
        node.next.prev = new_node
        node.next = new_node
        self._count += 1

    def _unlink(self, node: DoublyNode[T | None]) -> T:
        assert node.prev is not None and node.next is not None
        # no ifs: every node has neighbors
        node.prev.next = node.next
        node.next.prev = node.prev
        self._count -= 1
        return node.data  # type: ignore[return-value]

    def add_first(self, item: T) -> None:
        self._insert_after(self._sentinel, item)

    def add_last(self, item: T) -> None:
        assert self._sentinel.prev is not None
        self._insert_after(self._sentinel.prev, item)

    def remove_first(self) -> T:
        if self._count == 0:
            raise IndexError("remove from empty list")
        assert self._sentinel.next is not None
        return self._unlink(self._sentinel.next)

    def remove_last(self) -> T:
        if self._count == 0:
            raise IndexError("remove from empty list")
        assert self._sentinel.prev is not None
        return self._unlink(self._sentinel.prev)


def is_palindrome[T](items: DoublyLinkedList[T]) -> bool:
    """Exercise 9.4.3: walk from both ends toward the middle."""
    left, right = items.head, items.tail
    for _ in range(len(items) // 2):
        assert left is not None and right is not None
        if left.data != right.data:
            return False
        left, right = left.next, right.prev
    return True
