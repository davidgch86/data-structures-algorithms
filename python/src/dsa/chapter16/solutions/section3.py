"""Section 16.3: run-length encoding."""

from itertools import groupby


def rle_bits(row: str) -> list[int]:
    """Lengths of alternating runs of a bitmap row, always
    starting with a run of 0s.
    """
    runs = [len(list(run)) for _, run in groupby(row)]
    return [0, *runs] if row.startswith("1") else runs


def rle_ratio(text: str, encoded: str) -> float:
    """Encoded size divided by original size: below 1 means it
    got smaller.
    """
    return len(encoded) / len(text)
