import runpy
from pathlib import Path

EXAMPLES = (
    Path(__file__).parents[2]
    / "examples"
    / "chapter14_examples.py"
)


def test_examples_print_what_the_book_says(capsys):
    runpy.run_path(str(EXAMPLES))
    assert capsys.readouterr().out.splitlines() == [
        "3 6 3",
        "ABDECF DBEACF",
        "DEBFCA ABCDEF",
        "[2, 14, 42, 54, 60, 66, 72, 73, 75, 85]",
        "True False 2 85",
        "66 [66, 42, 14, 2, 54, 75, 73, 72, 85]",
        "['double left at 4', 'left at 4', 'double right at "
        "54', 'right at 52']",
        "['right at 54', 'double right at 43', 'double left at "
        "9', 'left at 48']",
        "[41, 9, 8, 4, 22, 40, 54, 48, 43, 52, 59, 55] 4",
    ]
