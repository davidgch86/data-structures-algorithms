"""Classes, protocols and generics (section 1.5)."""

import math
from collections.abc import Iterable
from dataclasses import dataclass
from typing import Protocol


class Shape(Protocol):
    def area(self) -> float: ...


@dataclass(frozen=True)
class Rectangle:
    width: float
    height: float

    def area(self) -> float:
        return self.width * self.height


@dataclass(frozen=True)
class Circle:
    radius: float

    def area(self) -> float:
        return math.pi * self.radius**2


def total_area(shapes: Iterable[Shape]) -> float:
    return sum(shape.area() for shape in shapes)


@dataclass(frozen=True)
class Pair[A, B]:
    first: A
    second: B

    def swap(self) -> "Pair[B, A]":
        return Pair(self.second, self.first)
