import pytest

from dsa.chapter01.basics import (
    average,
    count_even,
    countdown,
    grade_label,
)


def test_average_of_three_numbers():
    assert average([4, 8, 9]) == 7


def test_average_of_empty_list_raises():
    with pytest.raises(ValueError):
        average([])


@pytest.mark.parametrize(
    ("score", "label"),
    [
        (95, "excellent"),
        (90, "excellent"),
        (70, "pass"),
        (69, "fail"),
    ],
)
def test_grade_label(score, label):
    assert grade_label(score) == label


def test_count_even():
    assert count_even([1, 2, 3, 4, 6]) == 3
    assert count_even([]) == 0


def test_countdown():
    assert countdown(3) == [3, 2, 1]
    assert countdown(0) == []
