"""Section 5.3: fast power."""


def power_mod(base: int, exponent: int, modulus: int) -> int:
    """(base ** exponent) % modulus without ever building the
    huge number.
    """
    if exponent == 0:
        return 1 % modulus
    half = power_mod(base, exponent // 2, modulus)
    result = half * half % modulus
    if exponent % 2 == 1:
        result = result * base % modulus
    return result


def multiplications(exponent: int) -> int:
    """How many multiplications fast_power does for this
    exponent.
    """
    if exponent == 0:
        return 0
    # half * half
    steps = multiplications(exponent // 2) + 1
    if exponent % 2 == 1:
        steps += 1  # ... * base
    return steps
