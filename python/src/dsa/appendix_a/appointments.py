"""Appointments module: free slots from the clinic hours,
bookings, and undo with a stack.
"""

from dataclasses import dataclass
from datetime import date, datetime, time, timedelta

from dsa.appendix_a.users import Role, User
from dsa.chapter10.stacks import LinkedStack


@dataclass
class ClinicHours:
    """The super admin can change all of this."""

    opens: time = time(8)
    closes: time = time(18)
    # length of one appointment
    minutes: int = 60
    # Monday = 0 ... Friday = 4
    workdays: tuple[int, ...] = (0, 1, 2, 3, 4)

    def slots(self, day: date) -> list[datetime]:
        if self.minutes < 1:
            raise ValueError("minutes must be at least 1")
        if day.weekday() not in self.workdays:
            return []
        step = timedelta(minutes=self.minutes)
        current = datetime.combine(day, self.opens)
        end = datetime.combine(day, self.closes)
        result = []
        while current + step <= end:
            result.append(current)
            current += step
        return result


@dataclass(frozen=True)
class Change:
    # "book" or "cancel"
    action: str
    when: datetime
    client: str


class AppointmentBook:
    """Bookings live in a dictionary; every change goes on a
    stack so it can be undone.
    """

    def __init__(
        self, hours: ClinicHours | None = None
    ) -> None:
        self.hours = (
            hours if hours is not None else ClinicHours()
        )
        # slot -> client
        self._booked: dict[datetime, str] = {}
        self._history: LinkedStack[Change] = LinkedStack()

    def free_slots(self, day: date) -> list[datetime]:
        return [
            slot
            for slot in self.hours.slots(day)
            if slot not in self._booked
        ]

    def book(
        self, by: User, client: str, when: datetime
    ) -> None:
        if by.role is Role.CLIENT and by.username != client:
            raise PermissionError(
                "a client can only book for themselves"
            )
        if when not in self.hours.slots(when.date()):
            raise ValueError(
                f"{when:%Y-%m-%d %H:%M} is outside clinic hours"
            )
        if when in self._booked:
            raise ValueError(
                f"{when:%Y-%m-%d %H:%M} is already taken"
            )
        self._booked[when] = client
        self._history.push(Change("book", when, client))

    def cancel(self, by: User, when: datetime) -> None:
        client = self._booked.get(when)
        if client is None:
            raise KeyError(
                "there is no appointment at "
                f"{when:%Y-%m-%d %H:%M}"
            )
        if by.role is Role.CLIENT and by.username != client:
            raise PermissionError(
                "a client can only cancel their own "
                "appointments"
            )
        del self._booked[when]
        self._history.push(Change("cancel", when, client))

    def restore(self, when: datetime, client: str) -> None:
        """Loading a file is not a change the user can undo, so
        it skips the stack.
        """
        self._booked[when] = client

    def undo(self) -> Change:
        """Pop the last change and do the opposite. O(1)."""
        change = self._history.pop()
        if change.action == "book":
            del self._booked[change.when]
        else:
            self._booked[change.when] = change.client
        return change

    def appointments_of(self, client: str) -> list[datetime]:
        return sorted(
            when
            for when, owner in self._booked.items()
            if owner == client
        )

    def all(self) -> list[tuple[datetime, str]]:
        return sorted(self._booked.items())
