"""Event log: every action goes into an AVL tree ordered by
time, as the project asked.
"""

from collections.abc import Callable
from dataclasses import dataclass, field
from datetime import datetime

from dsa.chapter14.avl import AVLNode, AVLTree


@dataclass(frozen=True, order=True)
class Event:
    when: datetime
    # two events in the same instant still differ
    sequence: int
    user: str = field(compare=False)
    description: str = field(compare=False)


class EventLog:
    def __init__(
        self, clock: Callable[[], datetime] = datetime.now
    ) -> None:
        self._tree: AVLTree[Event] = AVLTree()
        # tests pass a fake clock
        self._clock = clock
        self._count = 0

    def __len__(self) -> int:
        return self._count

    def height(self) -> int:
        return self._tree.height()

    # O(log n)
    def record(self, user: str, description: str) -> Event:
        event = Event(
            self._clock(), self._count, user, description
        )
        self.restore(event)
        return event

    def restore(self, event: Event) -> None:
        self._tree.insert(event)
        self._count = max(self._count, event.sequence + 1)

    def between(
        self, start: datetime, end: datetime
    ) -> list[Event]:
        """Range search: skip every subtree that cannot hold a
        matching event.
        """
        found: list[Event] = []
        self._between(self._tree.root, start, end, found)
        return found

    def _between(
        self,
        node: AVLNode[Event] | None,
        start: datetime,
        end: datetime,
        found: list[Event],
    ) -> None:
        if node is None:
            return
        # there may be matches on the left
        if start <= node.value.when:
            self._between(node.left, start, end, found)
        if start <= node.value.when <= end:
            found.append(node.value)
        # there may be matches on the right
        if node.value.when <= end:
            self._between(node.right, start, end, found)

    def all(self) -> list[Event]:
        return self.between(datetime.min, datetime.max)
