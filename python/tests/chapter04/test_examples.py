import runpy
from pathlib import Path

EXAMPLES = (
    Path(__file__).parents[2]
    / "examples"
    / "chapter04_examples.py"
)


def test_examples_print_what_the_book_says(capsys):
    runpy.run_path(str(EXAMPLES))
    assert capsys.readouterr().out.splitlines() == [
        "[500, 500, 100, 100, 100, 50, 25, 10]",
        "[4, 1, 1]",
        "[3, 3]",
        "['standup', 'review', 'lunch']",
        "231.0",
        "['drill', 'saw']",
        "215.0 ['saw', 'toolbox']",
        "[0, 4, 7, 5, 2, 6, 1, 3]",
    ]
