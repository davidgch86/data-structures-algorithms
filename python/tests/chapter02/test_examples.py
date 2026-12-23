import runpy
from pathlib import Path

EXAMPLES = (
    Path(__file__).parents[2]
    / "examples"
    / "chapter02_examples.py"
)


def test_examples_print_what_the_book_says(capsys):
    runpy.run_path(str(EXAMPLES))
    assert capsys.readouterr().out.splitlines() == [
        "9",
        "999998",
        "999998",
        "10 10 45",
        "100 100 4950",
        "1000 1000 499500",
        "19",
        "19",
        "10 1000 1000000",
    ]
