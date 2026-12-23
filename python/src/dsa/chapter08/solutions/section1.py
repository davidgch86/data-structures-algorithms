"""Section 8.1: what an ADT is."""


class BoundedCounter:
    """A counter that only goes from 0 to limit. Nobody can
    break that rule from outside.
    """

    def __init__(self, limit: int) -> None:
        if limit < 0:
            raise ValueError("limit cannot be negative")
        self._limit = limit
        self._value = 0

    @property
    def value(self) -> int:
        return self._value

    def increment(self) -> bool:
        """Add one if there is room; return whether it
        changed."""
        if self._value == self._limit:
            return False
        self._value += 1
        return True

    def reset(self) -> None:
        self._value = 0
