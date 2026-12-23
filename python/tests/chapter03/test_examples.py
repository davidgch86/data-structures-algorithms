import runpy
from pathlib import Path

EXAMPLES = (
    Path(__file__).parents[2]
    / "examples"
    / "chapter03_examples.py"
)


def test_examples_print_what_the_book_says(capsys):
    runpy.run_path(str(EXAMPLES))
    assert capsys.readouterr().out.splitlines() == [
        "120",
        "factorial(4) calls factorial(3)",
        "  factorial(3) calls factorial(2)",
        "    factorial(2) calls factorial(1)",
        "      factorial(1) returns 1",
        "    factorial(2) returns 2",
        "  factorial(3) returns 6",
        "factorial(4) returns 24",
        "True",
        "20",
        "4321",
        "273",
        "10 55 177",
        "20 6765 21891",
        "30 832040 2692537",
    ]
