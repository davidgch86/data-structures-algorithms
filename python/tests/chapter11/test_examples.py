import runpy
from pathlib import Path

EXAMPLES = (
    Path(__file__).parents[2]
    / "examples"
    / "chapter11_examples.py"
)

TABLE = [
    "bubble",
    "improved bubble",
    "sinking",
    "selection",
    "counting selection",
    "insertion",
]


def test_examples_print_what_the_book_says(capsys):
    runpy.run_path(str(EXAMPLES))
    out = capsys.readouterr().out.splitlines()
    assert out[:6] == [
        "[1, 4, 2, 3, 5]",
        "[1, 2, 3, 4, 5]",
        "[1, 2, 3, 4, 5]",
        "[1, 2, 3, 4, 5]",
        "[60, 70, 85, 95] 6 3",
        "6",
    ]
    reversed_rows = [line.split()[-2:] for line in out[6:12]]
    sorted_rows = [line.split()[-2:] for line in out[12:18]]
    assert reversed_rows == [
        ["4950", m]
        for m in ["4950", "4950", "4950", "50", "0", "4950"]
    ]
    assert sorted_rows == [
        [c, "0"]
        for c in ["4950", "99", "4950", "4950", "4950", "99"]
    ]
