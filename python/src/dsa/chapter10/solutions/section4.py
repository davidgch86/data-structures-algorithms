"""Section 10.4: the queue."""

from dsa.chapter10.queues import CircularQueue, LinkedQueue


def hot_potato(names: list[str], passes: int) -> str:
    """Pass the sponge `passes` times; whoever holds it is free
    and leaves. The last one left washes the dishes.
    """
    circle: LinkedQueue[str] = LinkedQueue()
    for name in names:
        circle.enqueue(name)
    while circle.size() > 1:
        for _ in range(passes):
            # the front goes to the back
            circle.enqueue(circle.dequeue())
        # holding the potato: out
        circle.dequeue()
    return circle.dequeue()


class RecentMessages:
    """Keeps only the last `capacity` messages, dropping the
    oldest when full.
    """

    def __init__(self, capacity: int) -> None:
        self._queue: CircularQueue[str] = CircularQueue(
            capacity
        )

    def add(self, message: str) -> None:
        if self._queue.is_full():
            self._queue.dequeue()
        self._queue.enqueue(message)

    def all(self) -> list[str]:
        items = [
            self._queue.dequeue()
            for _ in range(self._queue.size())
        ]
        for item in items:
            self._queue.enqueue(item)
        return items
