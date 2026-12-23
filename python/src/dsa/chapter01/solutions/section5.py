"""Section 1.5: classes, protocols and generics."""

from dataclasses import dataclass


@dataclass(frozen=True)
class Square:
    side: float

    def area(self) -> float:
        return self.side * self.side


def last_or_default[T](items: list[T], default: T) -> T:
    return items[-1] if items else default


class TallyCounter:
    def __init__(self) -> None:
        self._count = 0

    @property
    def count(self) -> int:
        return self._count

    def click(self) -> None:
        self._count += 1

    def reset(self) -> None:
        self._count = 0
