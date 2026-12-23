import runpy
from pathlib import Path

EXAMPLES = (
    Path(__file__).parents[2]
    / "examples"
    / "chapter06_examples.py"
)


def test_examples_print_what_the_book_says(capsys):
    runpy.run_path(str(EXAMPLES))
    assert capsys.readouterr().out.splitlines() == [
        "2880067194370816120",
        "55 55",
        "2",
        "8",
        "None",
        "6",
        "48620",
        "215.0 ['saw', 'toolbox']",
        "TACA",
        "[4, 5, 6, 7, 8, 7, 6, 5]",
    ]
