import runpy
from pathlib import Path

EXAMPLES = (
    Path(__file__).parents[2]
    / "examples"
    / "chapter12_examples.py"
)


def test_examples_print_what_the_book_says(capsys):
    runpy.run_path(str(EXAMPLES))
    out = capsys.readouterr().out.splitlines()
    assert out[:5] == [
        "14 [8, 12, 19, 27, 30, 45, 51]",
        "[18, 22, 25, 31, 40]",
        "[1, 3, 5, 8]",
        "['T5', 'T2', 'T3', 'T1', 'T4']",
        "3 [2, 24, 45, 66, 75, 90, 170, 802]",
    ]
    names = [line.split()[0] for line in out[5:]]
    assert names == [
        "insertion",
        "shell",
        "merge",
        "quick",
        "heap",
    ]
    comparisons = [
        int(line.split()[1].replace(",", ""))
        for line in out[5:]
    ]
    # n² against n log n
    assert comparisons[0] > 50 * max(comparisons[1:])
