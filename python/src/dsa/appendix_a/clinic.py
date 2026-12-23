"""The clinic: one object that joins every module, logs each
action and saves to a file.
"""

import json
from collections.abc import Callable
from datetime import date, datetime, time
from pathlib import Path
from typing import Any

from dsa.appendix_a.appointments import (
    AppointmentBook,
    Change,
    ClinicHours,
)
from dsa.appendix_a.event_log import Event, EventLog
from dsa.appendix_a.records import (
    ClientRecord,
    Measurement,
    WaitingRoom,
)
from dsa.appendix_a.users import MENUS, Role, User, UserRegistry


class Clinic:
    def __init__(
        self, clock: Callable[[], datetime] = datetime.now
    ) -> None:
        self.users = UserRegistry()
        self.book = AppointmentBook()
        self.waiting_room = WaitingRoom()
        self.records: dict[str, ClientRecord] = {}
        self.log = EventLog(clock)

    def login(
        self, username: str, password: str
    ) -> User | None:
        user = self.users.authenticate(username, password)
        self.log.record(
            username, "login ok" if user else "login failed"
        )
        return user

    def menu(self, user: User) -> list[str]:
        return MENUS[user.role]

    def add_user(
        self,
        by: User,
        username: str,
        name: str,
        email: str,
        role: Role,
        password: str,
    ) -> User:
        if by.role is Role.CLIENT:
            raise PermissionError(
                "only administrators manage users"
            )
        if role is Role.SUPER_ADMIN:
            raise PermissionError(
                "there is only one super admin"
            )
        user = self.users.add(
            username, name, email, role, password
        )
        self.log.record(by.username, f"added user {username}")
        return user

    def book_appointment(
        self, by: User, client: str, when: datetime
    ) -> None:
        if self.users.find(client) is None:
            raise ValueError(f"unknown client: {client}")
        self.book.book(by, client, when)
        self.log.record(
            by.username,
            f"booked {when:%Y-%m-%d %H:%M} for {client}",
        )

    def cancel_appointment(
        self, by: User, when: datetime
    ) -> None:
        self.book.cancel(by, when)
        self.log.record(
            by.username, f"canceled {when:%Y-%m-%d %H:%M}"
        )

    def undo(self, by: User) -> Change:
        """Undo the last booking or cancellation of anyone, so
        clients cannot use it.
        """
        if by.role is Role.CLIENT:
            raise PermissionError(
                "only administrators undo changes"
            )
        change = self.book.undo()
        self.log.record(
            by.username,
            f"undid: {change.action} "
            f"{change.when:%Y-%m-%d %H:%M}",
        )
        return change

    def check_in(self, client: str) -> None:
        if self.users.find(client) is None:
            raise ValueError(f"unknown client: {client}")
        self.waiting_room.check_in(client)
        self.log.record(client, "checked in")

    def attend_next(
        self, by: User, measurement: Measurement
    ) -> str:
        if by.role is Role.CLIENT:
            raise PermissionError(
                "only administrators attend clients"
            )
        client = self.waiting_room.attend_next()
        self.records.setdefault(
            client, ClientRecord(client)
        ).add(measurement)
        self.log.record(by.username, f"attended {client}")
        return client

    def save(self, path: Path) -> None:
        """Write everything at the end of the session. While
        running, data lives in the ADTs.
        """
        hours = self.book.hours
        data: dict[str, Any] = {
            "hours": {
                "opens": hours.opens.isoformat(),
                "closes": hours.closes.isoformat(),
                "minutes": hours.minutes,
                "workdays": list(hours.workdays),
            },
            "users": [
                {
                    "username": u.username,
                    "name": u.name,
                    "email": u.email,
                    "role": u.role.value,
                    "password_hash": u.password_hash,
                }
                for u in self.users.all()
            ],
            "appointments": [
                {"when": when.isoformat(), "client": client}
                for when, client in self.book.all()
            ],
            "records": {
                client: [
                    {
                        "day": m.day.isoformat(),
                        "weight": m.weight,
                        "fat": m.fat,
                        "muscle": m.muscle,
                        "water": m.water,
                        "note": m.note,
                    }
                    for m in record.history()
                ]
                for client, record in self.records.items()
            },
            "events": [
                {
                    "when": e.when.isoformat(),
                    "sequence": e.sequence,
                    "user": e.user,
                    "description": e.description,
                }
                for e in self.log.all()
            ],
        }
        path.write_text(
            json.dumps(data, indent=2, ensure_ascii=False),
            encoding="utf-8",
        )

    @classmethod
    def load(
        cls,
        path: Path,
        clock: Callable[[], datetime] = datetime.now,
    ) -> "Clinic":
        """Read the file once at the start and rebuild every
        structure.
        """
        data = json.loads(path.read_text(encoding="utf-8"))
        clinic = cls(clock)
        h = data["hours"]
        clinic.book.hours = ClinicHours(
            time.fromisoformat(h["opens"]),
            time.fromisoformat(h["closes"]),
            h["minutes"],
            tuple(h["workdays"]),
        )
        for u in data["users"]:
            clinic.users.restore(
                User(
                    u["username"],
                    u["name"],
                    u["email"],
                    Role(u["role"]),
                    u["password_hash"],
                )
            )
        for a in data["appointments"]:
            clinic.book.restore(
                datetime.fromisoformat(a["when"]), a["client"]
            )
        for client, history in data["records"].items():
            record = clinic.records.setdefault(
                client, ClientRecord(client)
            )
            for m in history:
                record.add(
                    Measurement(
                        date.fromisoformat(m["day"]),
                        m["weight"],
                        m["fat"],
                        m["muscle"],
                        m["water"],
                        m["note"],
                    )
                )
        for e in data["events"]:
            clinic.log.restore(
                Event(
                    datetime.fromisoformat(e["when"]),
                    e["sequence"],
                    e["user"],
                    e["description"],
                )
            )
        return clinic


def new_clinic(
    super_admin_password: str,
    clock: Callable[[], datetime] = datetime.now,
) -> Clinic:
    """A fresh clinic has only the default super admin, who
    registers the first users.
    """
    clinic = Clinic(clock)
    clinic.users.add(
        "root",
        "Super Admin",
        "root@clinic.local",
        Role.SUPER_ADMIN,
        super_admin_password,
    )
    return clinic
