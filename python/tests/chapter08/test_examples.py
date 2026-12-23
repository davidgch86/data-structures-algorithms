import runpy
from pathlib import Path

EXAMPLES = (
    Path(__file__).parents[2]
    / "examples"
    / "chapter08_examples.py"
)


def test_examples_print_what_the_book_says(capsys):
    runpy.run_path(str(EXAMPLES))
    assert capsys.readouterr().out.splitlines() == [
        "Ana, Luis, Sofía | Ana, Luis, Sofía",
        "True",
        "1024 1023",
        "5/6 1/6",
        "True -1/2",
    ]
