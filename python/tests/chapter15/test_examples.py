import runpy
from pathlib import Path

EXAMPLES = (
    Path(__file__).parents[2]
    / "examples"
    / "chapter15_examples.py"
)


def test_examples_print_what_the_book_says(capsys):
    runpy.run_path(str(EXAMPLES))
    assert capsys.readouterr().out.splitlines() == [
        "7 10 5",
        "[[0.0, 4.0, 7.0], [0.0, 0.0, 1.0], [0.0, 0.0, 0.0]]",
        "['Cartago', 'San José', 'Heredia', 'Alajuela', "
        "'Puntarenas', 'Liberia', 'Limón']",
        "['Cartago', 'San José', 'Limón', 'Heredia', "
        "'Alajuela', 'Puntarenas', 'Liberia']",
        "230 ['San José', 'Alajuela', 'Puntarenas', 'Liberia']",
        "6 399",
        "399",
    ]
