"""Chapter 7 challenges."""

import random
from collections.abc import Iterable


def birthday_probability(
    people: int, trials: int, rng: random.Random
) -> float:
    """Estimated probability that at least two of the people
    share a birthday.
    """
    shared = 0
    for _ in range(trials):
        days = [rng.randrange(365) for _ in range(people)]
        if len(set(days)) < people:
            shared += 1
    return shared / trials


def reservoir_sample(
    stream: Iterable[int], k: int, rng: random.Random
) -> list[int]:
    """k values chosen uniformly from a stream whose length is
    unknown in advance.
    """
    sample: list[int] = []
    for seen, value in enumerate(stream, start=1):
        if len(sample) < k:
            sample.append(value)
        else:
            # keep the new value with probability k / seen
            j = rng.randrange(seen)
            if j < k:
                sample[j] = value
    return sample


def monty_hall(
    trials: int, switch: bool, rng: random.Random
) -> float:
    """Fraction of games won when the player always switches (or
    always stays).
    """
    wins = 0
    for _ in range(trials):
        car, pick = rng.randrange(3), rng.randrange(3)
        opened = next(
            d for d in range(3) if d not in (car, pick)
        )
        if switch:
            pick = next(
                d for d in range(3) if d not in (pick, opened)
            )
        wins += pick == car
    return wins / trials
