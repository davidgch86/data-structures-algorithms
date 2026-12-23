import runpy
from pathlib import Path

EXAMPLES = (
    Path(__file__).parents[2]
    / "examples"
    / "chapter01_examples.py"
)


def test_examples_print_what_the_book_says(capsys):
    runpy.run_path(str(EXAMPLES))
    assert capsys.readouterr().out.splitlines() == [
        "Ana is 31 years old",
        "7.0",
        "pass",
        "3 28",
        "True",
        "2",
        "7",
        "3.14",
        "Pair(first=31, second='Ana')",
        "0 2 4 6 ",
    ]
