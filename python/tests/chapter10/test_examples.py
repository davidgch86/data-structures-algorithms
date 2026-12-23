import runpy
from pathlib import Path

EXAMPLES = (
    Path(__file__).parents[2]
    / "examples"
    / "chapter10_examples.py"
)


def test_examples_print_what_the_book_says(capsys):
    runpy.run_path(str(EXAMPLES))
    assert capsys.readouterr().out.splitlines() == [
        "green red 2",
        "True",
        "True False",
        "14.0",
        "Ana 2",
        "[2, 3, 4]",
        "['T5', 'T2', 'T3', 'T1', 'T4']",
        "13",
    ]
