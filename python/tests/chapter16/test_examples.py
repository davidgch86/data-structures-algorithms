import runpy
from pathlib import Path

EXAMPLES = (
    Path(__file__).parents[2]
    / "examples"
    / "chapter16_examples.py"
)


def test_examples_print_what_the_book_says(capsys):
    runpy.run_path(str(EXAMPLES))
    assert capsys.readouterr().out.splitlines() == [
        "[0, 7] [0, 7]",
        "[0, 0, 1, 0, 1, 2, 3, 2]",
        "5G3A2C6T True",
        "{'a': '0', 'c': '100', 'd': '101', 'b': '110', 'r': "
        "'111'}",
        "23 88 abracadabra",
        "Dwdtxh do dpdqhfhu | Ataque al amanecer",
        "Lbmehp ix ozlvqqrc | Ataque al amanecer",
    ]
