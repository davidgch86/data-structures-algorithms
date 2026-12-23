import random

import pytest

from dsa.chapter07.solutions.challenges import (
    birthday_probability,
    monty_hall,
    reservoir_sample,
)
from dsa.chapter07.solutions.section1 import (
    fisher_yates,
    two_dice_counts,
)
from dsa.chapter07.solutions.section2 import (
    estimate_integral,
    pi_errors,
)
from dsa.chapter07.solutions.section3 import (
    fermat_test,
    freivalds,
)
from dsa.chapter07.solutions.section4 import (
    average_attempts,
    find_repeated,
)
from dsa.chapter07.solutions.section5 import (
    median,
    randomized_quicksort,
)


def test_two_dice_counts():
    counts = two_dice_counts(60_000, random.Random(1))
    assert sum(counts.values()) == 60_000
    assert max(counts, key=counts.get) == 7
    assert counts[2] < counts[7] / 3


def test_fisher_yates_is_a_permutation_and_uniform():
    rng = random.Random(2)
    values = [1, 2, 3]
    seen: dict[tuple[int, ...], int] = {}
    for _ in range(6000):
        result = fisher_yates(values, rng)
        assert sorted(result) == values
        seen[tuple(result)] = seen.get(tuple(result), 0) + 1
    assert len(seen) == 6
    assert all(800 < count < 1200 for count in seen.values())
    assert values == [1, 2, 3]


def test_numerical_estimates():
    rng = random.Random(3)
    assert (
        abs(
            estimate_integral(
                lambda x: x * x, 0, 3, 200_000, rng
            )
            - 9
        )
        < 0.1
    )
    errors = pi_errors([100, 1_000_000], rng)
    assert errors[1] < 0.01


def test_fermat_fooled_by_carmichael_finds_other_composites():
    rng = random.Random(4)
    assert fermat_test(97, 10, rng)
    assert not fermat_test(91, 10, rng)
    fooled = sum(fermat_test(561, 1, rng) for _ in range(200))
    assert fooled > 0


def test_freivalds():
    rng = random.Random(5)
    a = [[1, 2], [3, 4]]
    b = [[5, 6], [7, 8]]
    good = [[19, 22], [43, 50]]
    bad = [[19, 22], [43, 51]]
    assert freivalds(a, b, good, 20, rng)
    assert not freivalds(a, b, bad, 20, rng)


def test_las_vegas_solutions():
    rng = random.Random(6)
    assert 4 < average_attempts(8, 300, rng) < 12
    values = [7] * 50 + list(range(50))
    rng.shuffle(values)
    assert find_repeated(values, rng) == 7


@pytest.mark.parametrize("seed", range(10))
def test_median_and_quicksort(seed):
    rng = random.Random(seed)
    values = [
        rng.randint(0, 100) for _ in range(rng.randint(1, 30))
    ]
    ordered = sorted(values)
    n = len(values)
    expected = (
        ordered[n // 2]
        if n % 2
        else (ordered[n // 2 - 1] + ordered[n // 2]) / 2
    )
    assert median(values, rng) == expected
    assert randomized_quicksort(values, rng) == ordered


def test_challenges():
    rng = random.Random(7)
    assert (
        abs(birthday_probability(23, 20_000, rng) - 0.507)
        < 0.02
    )
    counts = [0] * 10
    for _ in range(10_000):
        for v in reservoir_sample(range(10), 3, rng):
            counts[v] += 1
    assert all(2700 < c < 3300 for c in counts)
    assert abs(monty_hall(30_000, True, rng) - 2 / 3) < 0.02
    assert abs(monty_hall(30_000, False, rng) - 1 / 3) < 0.02


def test_zero_rounds_are_rejected():
    rng = random.Random(1)
    with pytest.raises(ValueError):
        fermat_test(97, 0, rng)
    with pytest.raises(ValueError):
        freivalds([[1]], [[1]], [[2]], 0, rng)


def test_find_repeated_rejects_list_without_repeats():
    with pytest.raises(ValueError):
        find_repeated([1, 2, 3], random.Random(1))
