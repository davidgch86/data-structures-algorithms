import pytest

from dsa.chapter08.dynamic_array import DynamicArray
from dsa.chapter08.fixed_list import FixedList
from dsa.chapter08.fraction import Fraction
from dsa.chapter08.solutions.challenges import (
    ClockTime,
    Polynomial,
)
from dsa.chapter08.solutions.section1 import BoundedCounter
from dsa.chapter08.solutions.section2 import (
    index_of,
    remove_all,
)
from dsa.chapter08.solutions.section3 import InsertableFixedList
from dsa.chapter08.solutions.section4 import (
    ShrinkingArray,
    copies_growing_by_one,
)
from dsa.chapter08.solutions.section5 import (
    divide,
    harmonic,
    subtract,
)
from dsa.chapter08.solutions.section6 import SequenceView


def test_bounded_counter():
    counter = BoundedCounter(2)
    assert counter.increment() and counter.increment()
    assert not counter.increment()
    assert counter.value == 2
    counter.reset()
    assert counter.value == 0
    with pytest.raises(ValueError):
        BoundedCounter(-1)


@pytest.mark.parametrize(
    "items", [FixedList(10), DynamicArray()]
)
def test_functions_that_only_use_the_adt(items):
    for value in [1, 2, 1, 3, 1]:
        items.add(value)
    assert index_of(items, 3) == 3
    assert index_of(items, 9) == -1
    assert remove_all(items, 1) == 3
    assert [items.get(i) for i in range(items.size())] == [2, 3]


def test_insertable_fixed_list():
    items = InsertableFixedList(4)
    items.add("b")
    items.insert(0, "a")
    items.insert(2, "d")
    items.insert(2, "c")
    assert [items.get(i) for i in range(items.size())] == [
        "a",
        "b",
        "c",
        "d",
    ]
    with pytest.raises(OverflowError):
        items.insert(0, "z")
    with pytest.raises(IndexError):
        InsertableFixedList(3).insert(1, "x")


def test_growth_costs():
    assert copies_growing_by_one(1000) == 499_500
    items = ShrinkingArray()
    for i in range(64):
        items.add(i)
    assert items.capacity() == 64
    while items.size() > 3:
        items.remove_at(0)
    assert items.capacity() <= 16
    assert [items.get(i) for i in range(3)] == [61, 62, 63]


def test_fraction_helpers():
    assert subtract(Fraction(1, 2), Fraction(1, 3)) == Fraction(
        1, 6
    )
    assert divide(Fraction(1, 2), Fraction(3, 4)) == Fraction(
        2, 3
    )
    with pytest.raises(ZeroDivisionError):
        divide(Fraction(1), Fraction(0))
    assert harmonic(4) == Fraction(25, 12)


def test_sequence_view():
    items = DynamicArray()
    for value in "abcab":
        items.add(value)
    view = SequenceView(items)
    assert len(view) == 5 and view[-1] == "b" and "c" in view
    assert list(view) == list("abcab")
    assert view.index("c") == 2 and view.count("a") == 2
    assert view[1:3] == ["b", "c"]


def test_polynomial():
    p = Polynomial([1, 0, 3])
    q = Polynomial([-1, 2])
    assert p.degree == 2 and Polynomial([0, 0]).degree == -1
    assert p.evaluate(2) == 13
    assert p + q == Polynomial([0, 2, 3])
    assert p * q == Polynomial([-1, 2, -3, 6])
    assert (p * q).evaluate(5) == p.evaluate(5) * q.evaluate(5)


def test_clock_time():
    assert str(ClockTime(23, 45).add_minutes(30)) == "00:15"
    assert str(ClockTime(8, 5).add_minutes(-10)) == "07:55"
    assert str(ClockTime(0, 0).add_minutes(24 * 60)) == "00:00"
    with pytest.raises(ValueError):
        ClockTime(24, 0)
