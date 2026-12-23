import runpy
from pathlib import Path

EXAMPLES = (
    Path(__file__).parents[2]
    / "examples"
    / "chapter05_examples.py"
)


def test_examples_print_what_the_book_says(capsys):
    runpy.run_path(str(EXAMPLES))
    assert capsys.readouterr().out.splitlines() == [
        "9",
        "7",
        "-1",
        "1024",
        "1594323",
        "[('A', 'B'), ('A', 'C'), ('B', 'C')]",
        "1023",
        "[1, 2, 3, 4, 9, 10]",
        "[8, 12, 19, 27, 30, 45, 51]",
        "2692537",
        "9",
    ]
