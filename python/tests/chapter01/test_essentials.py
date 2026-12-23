import math

import pytest

from dsa.chapter01.bank_account import BankAccount
from dsa.chapter01.collections_tour import (
    unique_sorted,
    word_frequencies,
)
from dsa.chapter01.sequences import even_numbers
from dsa.chapter01.shapes import (
    Circle,
    Pair,
    Rectangle,
    total_area,
)


def test_word_frequencies_ignores_case():
    assert word_frequencies("the cat and The dog") == {
        "the": 2,
        "cat": 1,
        "and": 1,
        "dog": 1,
    }


def test_unique_sorted():
    assert unique_sorted(["pear", "apple", "pear"]) == [
        "apple",
        "pear",
    ]


def test_total_area():
    shapes = [Rectangle(2, 3), Circle(1)]
    assert total_area(shapes) == pytest.approx(6 + math.pi)


def test_pair_swap():
    assert Pair("Ana", 31).swap() == Pair(31, "Ana")


def test_even_numbers_is_lazy():
    numbers = even_numbers(6)
    assert next(numbers) == 0
    assert list(numbers) == [2, 4, 6]


def test_bank_account():
    account = BankAccount("Ana", 100)
    account.deposit(50)
    account.withdraw(30)
    assert account.balance == 120
    with pytest.raises(ValueError, match="insufficient funds"):
        account.withdraw(500)
    with pytest.raises(ValueError, match="positive"):
        account.deposit(0)
    assert account.balance == 120
    with pytest.raises(ValueError, match="negative"):
        BankAccount("Luis", -100)
