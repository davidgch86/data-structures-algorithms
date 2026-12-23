"""Chapter 8 challenges."""


class Polynomial:
    """Coefficients from the constant term up: [1, 0, 3] is 1 +
    3x^2. No trailing zeros.
    """

    def __init__(self, coefficients: list[int]) -> None:
        trimmed = list(coefficients)
        while trimmed and trimmed[-1] == 0:
            trimmed.pop()
        self._coefficients = trimmed

    @property
    def degree(self) -> int:
        # -1 for the zero polynomial
        return len(self._coefficients) - 1

    def evaluate(self, x: int) -> int:
        result = 0
        # Horner's rule
        for coefficient in reversed(self._coefficients):
            result = result * x + coefficient
        return result

    def __add__(self, other: "Polynomial") -> "Polynomial":
        size = max(
            len(self._coefficients), len(other._coefficients)
        )
        a = self._coefficients + [0] * (
            size - len(self._coefficients)
        )
        b = other._coefficients + [0] * (
            size - len(other._coefficients)
        )
        return Polynomial(
            [x + y for x, y in zip(a, b, strict=True)]
        )

    def __mul__(self, other: "Polynomial") -> "Polynomial":
        if not self._coefficients or not other._coefficients:
            return Polynomial([])
        result = [0] * (
            len(self._coefficients)
            + len(other._coefficients)
            - 1
        )
        for i, a in enumerate(self._coefficients):
            for j, b in enumerate(other._coefficients):
                result[i + j] += a * b
        return Polynomial(result)

    def __eq__(self, other: object) -> bool:
        return (
            isinstance(other, Polynomial)
            and self._coefficients == other._coefficients
        )

    def __hash__(self) -> int:
        return hash(tuple(self._coefficients))


class ClockTime:
    """A time of day from 00:00 to 23:59. Adding minutes wraps
    around midnight.
    """

    def __init__(self, hours: int, minutes: int) -> None:
        if not (0 <= hours < 24 and 0 <= minutes < 60):
            raise ValueError("not a valid time of day")
        # one number inside, two outside
        self._minutes = hours * 60 + minutes

    @property
    def hours(self) -> int:
        return self._minutes // 60

    @property
    def minutes(self) -> int:
        return self._minutes % 60

    def add_minutes(self, amount: int) -> "ClockTime":
        total = (self._minutes + amount) % (24 * 60)
        return ClockTime(total // 60, total % 60)

    def __str__(self) -> str:
        return f"{self.hours:02d}:{self.minutes:02d}"
