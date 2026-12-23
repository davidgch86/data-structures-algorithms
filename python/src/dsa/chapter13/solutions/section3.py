"""Section 13.3: hash functions."""

from dsa.chapter13.hashing import polynomial_hash


def bucket_counts(keys: list[str], buckets: int) -> list[int]:
    """How many keys land in each bucket with
    polynomial_hash."""
    counts = [0] * buckets
    for key in keys:
        counts[polynomial_hash(key, buckets)] += 1
    return counts


def first_collision(
    keys: list[str], buckets: int
) -> tuple[str, str] | None:
    """The first two keys that share a bucket, or None."""
    seen: dict[int, str] = {}
    for key in keys:
        h = polynomial_hash(key, buckets)
        if h in seen:
            return seen[h], key
        seen[h] = key
    return None
