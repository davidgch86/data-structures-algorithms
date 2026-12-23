import runpy
from pathlib import Path

EXAMPLES = (
    Path(__file__).parents[2]
    / "examples"
    / "chapter13_examples.py"
)


def test_examples_print_what_the_book_says(capsys):
    runpy.run_path(str(EXAMPLES))
    assert capsys.readouterr().out.splitlines() == [
        "1 -1",
        "617283 -1",
        "1 4",
        "[4, 3, 6, 3]",
        "8888-3333 2 False",
        "value 35 5",
    ]
