"""Client records: the waiting room is a queue; each client's
history is an AVL tree.
"""

from collections.abc import Iterator
from dataclasses import dataclass
from datetime import date

from dsa.chapter10.queues import LinkedQueue
from dsa.chapter14.avl import AVLNode, AVLTree


def in_order[T](node: AVLNode[T] | None) -> Iterator[T]:
    """Left, root, right: a search tree comes out sorted."""
    if node is not None:
        yield from in_order(node.left)
        yield node.value
        yield from in_order(node.right)


@dataclass(frozen=True)
class Measurement:
    day: date
    # kilograms
    weight: float
    # percentages from 0 to 100
    fat: float
    muscle: float
    water: float
    note: str = ""

    def __post_init__(self) -> None:
        if self.weight <= 0:
            raise ValueError(
                f"weight must be positive, got {self.weight}"
            )
        for name in ("fat", "muscle", "water"):
            value = getattr(self, name)
            if not 0 <= value <= 100:
                raise ValueError(
                    f"{name} must be a percentage, got {value}"
                )


class ClientRecord:
    def __init__(self, client: str) -> None:
        self.client = client
        # sorted by day; the counter breaks ties by arrival
        self._history: AVLTree[
            tuple[date, int, Measurement]
        ] = AVLTree()
        self._count = 0

    def add(self, measurement: Measurement) -> None:  # O(log n)
        self._history.insert(
            (measurement.day, self._count, measurement)
        )
        self._count += 1

    # oldest first
    def history(self) -> list[Measurement]:
        return [
            measurement
            for _, _, measurement in in_order(
                self._history.root
            )
        ]

    def progress(self) -> dict[str, float]:
        """Change from the first measurement to the last one."""
        history = self.history()
        if len(history) < 2:
            return {}
        first, last = history[0], history[-1]
        return {
            name: round(
                getattr(last, name) - getattr(first, name), 1
            )
            for name in ("weight", "fat", "muscle", "water")
        }

    def chart(self, name: str, width: int = 30) -> list[str]:
        """A text bar chart: good enough to see a trend in the
        console. The shortest bar is the lowest value, not zero,
        so a change of one or two kilograms still shows.
        """
        history = self.history()
        values = [getattr(m, name) for m in history]
        low = min(values, default=0)
        span = max(values, default=0) - low
        lines = []
        for m in history:
            value = getattr(m, name)
            hashes = "#" * bar(value, low, span, width)
            lines.append(f"{m.day:%Y-%m-%d} {hashes} {value}")
        return lines


def bar(
    value: float, low: float, span: float, width: int
) -> int:
    """From 1 hash for the lowest value to width for the top."""
    if span == 0:
        # every value is the same; avoid dividing by zero
        return width
    return 1 + round((width - 1) * (value - low) / span)


class WaitingRoom:
    """Clients are attended in the order they arrive: first in,
    first out.
    """

    def __init__(self) -> None:
        self._queue: LinkedQueue[str] = LinkedQueue()

    def check_in(self, client: str) -> None:  # O(1)
        self._queue.enqueue(client)

    def attend_next(self) -> str:  # O(1)
        return self._queue.dequeue()

    def size(self) -> int:
        return self._queue.size()
