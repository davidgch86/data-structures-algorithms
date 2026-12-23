"""Chapter 10 challenges."""

from dsa.chapter10.stacks import LinkedStack


class QueueWithTwoStacks[T]:
    """A queue built from two stacks: O(1) amortized per
    operation.
    """

    def __init__(self) -> None:
        self._inbox: LinkedStack[T] = LinkedStack()
        self._outbox: LinkedStack[T] = LinkedStack()

    def enqueue(self, item: T) -> None:
        self._inbox.push(item)

    def dequeue(self) -> T:
        if self._outbox.is_empty():
            # pour: the oldest ends on top
            while not self._inbox.is_empty():
                self._outbox.push(self._inbox.pop())
        return self._outbox.pop()

    def size(self) -> int:
        return self._inbox.size() + self._outbox.size()


class MinStack:
    """A stack of numbers that also answers min() in O(1)."""

    def __init__(self) -> None:
        self._items: LinkedStack[int] = LinkedStack()
        # the minimum at each height
        self._mins: LinkedStack[int] = LinkedStack()

    def push(self, item: int) -> None:
        self._items.push(item)
        self._mins.push(
            item
            if self._mins.is_empty()
            else min(item, self._mins.peek())
        )

    def pop(self) -> int:
        self._mins.pop()
        return self._items.pop()

    def min(self) -> int:
        return self._mins.peek()


def mirror_stack[T](stack: LinkedStack[T]) -> LinkedStack[T]:
    """A new stack with the items upside down; the original is
    left as it was.
    """
    temporary: LinkedStack[T] = LinkedStack()
    mirror: LinkedStack[T] = LinkedStack()
    while not stack.is_empty():
        item = stack.pop()
        temporary.push(item)
        # the original bottom ends on top
        mirror.push(item)
    while not temporary.is_empty():
        # rebuild the original
        stack.push(temporary.pop())
    return mirror
