"""Every snippet of chapter 8 that prints something."""

from dsa.chapter08.dynamic_array import DynamicArray
from dsa.chapter08.fixed_list import FixedList
from dsa.chapter08.fraction import Fraction
from dsa.chapter08.list_adt import ListADT


def describe(items: ListADT[str]) -> str:
    """Works with ANY implementation of the list ADT."""
    return ", ".join(items.get(i) for i in range(items.size()))


fixed: FixedList[str] = FixedList(3)
dynamic: DynamicArray[str] = DynamicArray()
for name in ["Ana", "Luis", "Sofía"]:
    fixed.add(name)
    dynamic.add(name)
print(describe(fixed), "|", describe(dynamic))
# Ana, Luis, Sofía | Ana, Luis, Sofía
print(fixed.is_full())
# True

numbers: DynamicArray[int] = DynamicArray()
for i in range(1000):
    numbers.add(i)
print(numbers.capacity(), numbers.copies)
# 1024 1023

half = Fraction(1, 2)
third = Fraction(1, 3)
print(half + third, half * third)
# 5/6 1/6
print(Fraction(2, 4) == half, Fraction(3, -6))
# True -1/2
