import pytest

from dsa.chapter08.dynamic_array import DynamicArray
from dsa.chapter08.fixed_list import FixedList
from dsa.chapter08.fraction import Fraction


@pytest.fixture(params=["fixed", "dynamic"])
def make_list(request):
    if request.param == "fixed":
        return lambda: FixedList(10)
    return DynamicArray


def test_both_implementations_keep_the_same_promises(make_list):
    items = make_list()
    assert items.is_empty() and items.size() == 0
    for value in [10, 20, 30, 40]:
        items.add(value)
    assert items.size() == 4 and items.get(2) == 30
    assert items.remove_at(1) == 20
    assert [items.get(i) for i in range(items.size())] == [
        10,
        30,
        40,
    ]
    with pytest.raises(IndexError):
        items.get(3)
    with pytest.raises(IndexError):
        items.remove_at(-1)


def test_fixed_list_fills_up():
    items = FixedList(2)
    items.add("a")
    items.add("b")
    assert items.is_full()
    with pytest.raises(OverflowError):
        items.add("c")
    with pytest.raises(ValueError):
        FixedList(0)


def test_dynamic_array_doubles_and_copies_less_than_2n():
    items = DynamicArray()
    capacities = []
    for i in range(17):
        items.add(i)
        capacities.append(items.capacity())
    assert capacities[:5] == [1, 2, 4, 4, 8]
    assert items.capacity() == 32
    for n in (10, 100, 1000, 5000):
        array = DynamicArray()
        for i in range(n):
            array.add(i)
        assert array.copies < 2 * n


def test_fraction_invariant_and_operations():
    assert repr(Fraction(6, 8)) == "3/4"
    assert repr(Fraction(-1, -2)) == "1/2"
    assert repr(Fraction(0, 5)) == "0/1"
    assert Fraction(1, 2) + Fraction(1, 2) == Fraction(1)
    assert Fraction(2, 3) * Fraction(3, 4) == Fraction(1, 2)
    assert (
        len({Fraction(1, 2), Fraction(2, 4), Fraction(3, 6)})
        == 1
    )
    assert Fraction(1, 2) != "1/2"
    with pytest.raises(ZeroDivisionError):
        Fraction(1, 0)
