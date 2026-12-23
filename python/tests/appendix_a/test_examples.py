import runpy
from pathlib import Path

EXAMPLES = (
    Path(__file__).parents[2]
    / "examples"
    / "appendix_a_examples.py"
)


def test_examples_print_what_the_book_says(capsys):
    runpy.run_path(str(EXAMPLES))
    lines = capsys.readouterr().out.splitlines()
    assert lines[:2] == ["['ana', 'luis']", "True"]
    assert lines[3:11] == [
        "a client can only book for themselves",
        "Change(action='book', when=datetime.datetime(2027, 3, "
        "1, 10, 0), client='luis')",
        "luis",
        "['2027-01-04', '2027-02-01', '2027-03-01']",
        "{'weight': -3.5, 'fat': -3.5, 'muscle': 0.0, 'water': "
        "0.0}",
        "2027-01-04 #################### 72.0",
        "2027-02-01 ########## 70.2",
        "2027-03-01 # 68.5",
    ]
    assert lines[-4:] == [
        "19 5",
        "sofia",
        "carla",
        "True 2027-03-02 08:00 64.0",
    ]
