import pytest

from dsa.chapter01.bank_account import BankAccount
from dsa.chapter01.shapes import Rectangle, total_area
from dsa.chapter01.solutions.section3 import (
    fizzbuzz,
    sum_digits,
)
from dsa.chapter01.solutions.section4 import (
    dedupe_keep_order,
    invert,
    most_frequent,
)
from dsa.chapter01.solutions.section5 import (
    Square,
    TallyCounter,
    last_or_default,
)
from dsa.chapter01.solutions.section6 import chunked, squares
from dsa.chapter01.solutions.section7 import parse_age, transfer


def test_fizzbuzz():
    assert fizzbuzz(15) == [
        "1", "2", "Fizz", "4", "Buzz", "Fizz", "7", "8",
        "Fizz", "Buzz", "11", "Fizz", "13", "14", "FizzBuzz",
    ]  # fmt: skip


def test_sum_digits():
    assert sum_digits(4096) == 19
    assert sum_digits(-12) == 3
    assert sum_digits(0) == 0


def test_most_frequent():
    assert most_frequent(["a", "b", "b", "a", "c"]) == "a"
    assert most_frequent(["x", "y", "y"]) == "y"
    with pytest.raises(ValueError):
        most_frequent([])


def test_dedupe_keep_order():
    assert dedupe_keep_order([3, 1, 3, 2, 1]) == [3, 1, 2]


def test_invert():
    assert invert({"Ana": "B", "Luis": "A", "Sofía": "B"}) == {
        "B": ["Ana", "Sofía"],
        "A": ["Luis"],
    }


def test_square_is_a_shape():
    assert Square(3).area() == 9
    assert total_area([Square(2), Rectangle(1, 2)]) == 6


def test_last_or_default():
    assert last_or_default([1, 2, 3], 0) == 3
    assert last_or_default([], "none") == "none"


def test_tally_counter():
    counter = TallyCounter()
    counter.click()
    counter.click()
    assert counter.count == 2
    counter.reset()
    assert counter.count == 0


def test_squares():
    assert list(squares(30)) == [1, 4, 9, 16, 25]


def test_chunked():
    assert list(chunked(range(7), 3)) == [
        [0, 1, 2],
        [3, 4, 5],
        [6],
    ]
    assert list(chunked([], 2)) == []
    with pytest.raises(ValueError):
        list(chunked([1], 0))


def test_parse_age():
    assert parse_age(" 42 ") == 42
    with pytest.raises(ValueError, match="not a number"):
        parse_age("forty")
    with pytest.raises(ValueError, match="out of range"):
        parse_age("-1")


def test_transfer_moves_money():
    ana, luis = BankAccount("Ana", 100), BankAccount("Luis")
    transfer(ana, luis, 40)
    assert (ana.balance, luis.balance) == (60, 40)


def test_failed_transfer_changes_nothing():
    ana, luis = BankAccount("Ana", 100), BankAccount("Luis")
    with pytest.raises(ValueError):
        transfer(ana, luis, 500)
    assert (ana.balance, luis.balance) == (100, 0)
