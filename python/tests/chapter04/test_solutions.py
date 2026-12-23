from dsa.chapter04.greedy import (
    COLONES,
    Item,
    Meeting,
    select_meetings,
)
from dsa.chapter04.solutions.challenges import (
    solve_maze,
    solve_sudoku,
)
from dsa.chapter04.solutions.section1 import change_breakdown
from dsa.chapter04.solutions.section2 import (
    min_rooms,
    select_shortest_first,
)
from dsa.chapter04.solutions.section3 import fractional_plan
from dsa.chapter04.solutions.section4 import (
    first_greedy_failure,
    subset_sum,
)
from dsa.chapter04.solutions.section5 import knapsack_nodes
from dsa.chapter04.solutions.section6 import (
    board_to_text,
    count_n_queens,
)


def test_change_breakdown():
    assert change_breakdown(1385, COLONES) == {
        500: 2,
        100: 3,
        50: 1,
        25: 1,
        10: 1,
    }


def test_shortest_first_can_lose():
    meetings = [
        Meeting("long1", 0, 5),
        Meeting("short", 4, 6),
        Meeting("long2", 5, 10),
    ]
    assert len(select_shortest_first(meetings)) == 1
    assert len(select_meetings(meetings)) == 2


def test_min_rooms():
    meetings = [
        Meeting("a", 9, 12), Meeting("b", 9, 10),
        Meeting("c", 10, 11), Meeting("d", 11, 13),
    ]  # fmt: skip
    assert min_rooms(meetings) == 2
    assert min_rooms([]) == 0


def test_fractional_plan():
    tools = [
        Item("drill", 8, 56),
        Item("saw", 15, 90),
        Item("toolbox", 25, 125),
    ]
    assert fractional_plan(tools, 40) == [
        ("drill", 1.0),
        ("saw", 1.0),
        ("toolbox", 17 / 25),
    ]


def test_first_greedy_failure():
    assert first_greedy_failure([4, 3, 1], 20) == 6
    assert first_greedy_failure(COLONES, 200) is None
    assert first_greedy_failure([25, 10, 5, 1], 200) is None


def test_subset_sum():
    found = subset_sum([14, 6, 21, 9, 11], 26)
    assert found is not None and sum(found) == 26
    assert subset_sum([14, 6, 21, 9, 11], 28) is None
    assert subset_sum([], 0) == []


def test_pruning_explores_fewer_nodes():
    items = [
        Item(str(i), w, v)
        for i, (w, v) in enumerate(
            [
                (12, 4),
                (2, 2),
                (1, 1),
                (1, 2),
                (4, 10),
                (3, 7),
                (7, 8),
                (5, 6),
                (6, 9),
                (8, 9),
            ]
        )
    ]
    assert knapsack_nodes(
        items, 15, prune=True
    ) < knapsack_nodes(items, 15, prune=False)


def test_count_n_queens():
    assert [count_n_queens(n) for n in range(1, 9)] == [
        1,
        0,
        0,
        2,
        10,
        4,
        40,
        92,
    ]


def test_board_to_text():
    assert (
        board_to_text([1, 3, 0, 2])
        == ". Q . .\n. . . Q\nQ . . .\n. . Q ."
    )


def test_solve_sudoku():
    puzzle = [
        [5, 3, 0, 0, 7, 0, 0, 0, 0],
        [6, 0, 0, 1, 9, 5, 0, 0, 0],
        [0, 9, 8, 0, 0, 0, 0, 6, 0],
        [8, 0, 0, 0, 6, 0, 0, 0, 3],
        [4, 0, 0, 8, 0, 3, 0, 0, 1],
        [7, 0, 0, 0, 2, 0, 0, 0, 6],
        [0, 6, 0, 0, 0, 0, 2, 8, 0],
        [0, 0, 0, 4, 1, 9, 0, 0, 5],
        [0, 0, 0, 0, 8, 0, 0, 7, 9],
    ]
    assert solve_sudoku(puzzle)
    digits = set(range(1, 10))
    assert all(set(row) == digits for row in puzzle)
    assert all(
        {puzzle[r][c] for r in range(9)} == digits
        for c in range(9)
    )


def test_solve_maze():
    maze = [
        "S.#.",
        ".##.",
        "...E",
    ]
    path = solve_maze(maze)
    assert (
        path is not None
        and path[0] == (0, 0)
        and path[-1] == (2, 3)
    )
    assert solve_maze(["S#E"]) is None


def test_solve_sudoku_rejects_broken_clues():
    solved = [
        [(3 * (r % 3) + r // 3 + c) % 9 + 1 for c in range(9)]
        for r in range(9)
    ]
    assert solve_sudoku([row[:] for row in solved])
    full = [row[:] for row in solved]
    # two equal digits in the first row
    full[0][0] = full[0][1]
    assert not solve_sudoku(full)
    open_grid = [row[:] for row in full]
    open_grid[8][8] = 0
    assert not solve_sudoku(open_grid)
