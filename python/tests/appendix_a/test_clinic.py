from datetime import date, datetime, time

import pytest

from dsa.appendix_a.appointments import (
    AppointmentBook,
    ClinicHours,
)
from dsa.appendix_a.clinic import Clinic, new_clinic
from dsa.appendix_a.event_log import EventLog
from dsa.appendix_a.records import (
    ClientRecord,
    Measurement,
    WaitingRoom,
)
from dsa.appendix_a.users import (
    Role,
    User,
    UserRegistry,
    hash_password,
    verify_password,
)


def client(name: str) -> User:
    return User(name, name, f"{name}@mail.cr", Role.CLIENT, "")


def test_passwords_are_salted_and_verified():
    first, second = (
        hash_password("same-password"),
        hash_password("same-password"),
    )
    # different salts
    assert first != second
    assert verify_password("same-password", first)
    assert not verify_password("other-password", first)
    assert hash_password("x", bytes(16)) == hash_password(
        "x", bytes(16)
    )


def test_registry_crud_and_pages():
    users = UserRegistry()
    for name in "abcde":
        users.add(
            name,
            name.upper(),
            f"{name}@mail.cr",
            Role.CLIENT,
            "password1",
        )
    assert [u.username for u in users.page(3, 2)] == ["e"]
    assert users.page(4, 2) == []
    with pytest.raises(ValueError):
        users.add(
            "a", "A", "a@mail.cr", Role.CLIENT, "password1"
        )
    with pytest.raises(ValueError):
        users.add(
            "f", "F", "not-an-email", Role.CLIENT, "password1"
        )
    assert users.change_password(
        "b", "password1", "new-password"
    )
    assert users.authenticate("b", "new-password") is not None
    assert users.remove("c") and not users.remove("c")
    assert len(users) == 4


def test_slots_follow_the_clinic_hours():
    hours = ClinicHours(time(8), time(12, 30), 90)
    assert [s.hour for s in hours.slots(date(2027, 3, 1))] == [
        8,
        9,
        11,
    ]
    assert hours.slots(date(2027, 3, 6)) == []  # Saturday


def test_book_cancel_and_undo():
    book = AppointmentBook()
    ana = client("ana")
    when = datetime(2027, 3, 2, 8)
    book.book(ana, "ana", when)
    with pytest.raises(ValueError):
        book.book(ana, "ana", when)
    with pytest.raises(ValueError):
        book.book(ana, "ana", datetime(2027, 3, 2, 18))
    book.cancel(ana, when)
    assert book.appointments_of("ana") == []
    # undo the cancel
    book.undo()
    assert book.appointments_of("ana") == [when]
    # undo the booking
    book.undo()
    assert book.all() == []
    with pytest.raises(IndexError):
        book.undo()


def test_waiting_room_is_first_in_first_out():
    room = WaitingRoom()
    for name in ["ana", "luis", "sofia"]:
        room.check_in(name)
    assert [room.attend_next() for _ in range(3)] == [
        "ana",
        "luis",
        "sofia",
    ]


def test_measurements_are_validated_and_sorted_by_date():
    with pytest.raises(ValueError):
        Measurement(date(2027, 1, 1), 70, 120, 30, 50)
    record = ClientRecord("ana")
    for day in [5, 1, 3]:
        record.add(
            Measurement(
                date(2027, 1, day), 70 - day, 30, 30, 50
            )
        )
    assert [m.day.day for m in record.history()] == [1, 3, 5]
    assert record.progress()["weight"] == -4


def test_event_log_range_search():
    ticks = iter(range(100))
    log = EventLog(lambda: datetime(2027, 1, 1, 8, next(ticks)))
    for i in range(20):
        log.record("ana", f"event {i}")
    found = log.between(
        datetime(2027, 1, 1, 8, 5), datetime(2027, 1, 1, 8, 9)
    )
    assert [e.description for e in found] == [
        f"event {i}" for i in range(5, 10)
    ]
    # AVL: about log2(20)
    assert log.height() <= 5


def test_save_and_load_keep_everything(tmp_path):
    clinic = new_clinic("Root#2027!")
    root = clinic.login("root", "Root#2027!")
    assert root is not None
    with pytest.raises(PermissionError):
        clinic.add_user(
            root,
            "boss",
            "Boss",
            "boss@mail.cr",
            Role.SUPER_ADMIN,
            "password1",
        )
    ana = clinic.add_user(
        root,
        "ana",
        "Ana",
        "ana@mail.cr",
        Role.CLIENT,
        "password1",
    )
    clinic.book_appointment(ana, "ana", datetime(2027, 3, 1, 9))
    clinic.check_in("ana")
    clinic.attend_next(
        root, Measurement(date(2027, 3, 1), 70, 30, 30, 50)
    )
    path = tmp_path / "clinic.json"
    clinic.save(path)
    again = Clinic.load(path)
    assert again.login("ana", "password1") is not None
    assert again.book.appointments_of("ana") == [
        datetime(2027, 3, 1, 9)
    ]
    assert len(again.records["ana"].history()) == 1
    # plus the new login
    assert len(again.log) == len(clinic.log) + 1
    with pytest.raises(IndexError):
        # loading is not undoable
        again.book.undo()


def measurement(day, weight=70, fat=30, note=""):
    return Measurement(
        date(2027, 1, day), weight, fat, 30, 50, note
    )


def test_same_day_measurements_keep_their_arrival_order():
    record = ClientRecord("ana")
    record.add(measurement(1, 72))
    record.add(measurement(1, 70, note="before lunch"))
    record.add(measurement(1, 70, note="after lunch"))
    assert [m.note for m in record.history()] == [
        "",
        "before lunch",
        "after lunch",
    ]
    assert record.progress()["weight"] == -2


def test_chart_starts_at_the_lowest_value():
    record = ClientRecord("ana")
    for day, weight in [(1, 72.0), (2, 70.2), (3, 68.5)]:
        record.add(measurement(day, weight=weight))
    chart = record.chart("weight", 20)
    bars = [line.split()[1] for line in chart]
    assert [len(b) for b in bars] == [20, 10, 1]


def test_chart_of_equal_values_has_full_bars():
    record = ClientRecord("ana")
    record.add(measurement(1, fat=0))
    record.add(measurement(2, fat=0))
    assert record.chart("fat", 3) == [
        "2027-01-01 ### 0",
        "2027-01-02 ### 0",
    ]
    assert ClientRecord("luis").chart("fat") == []


def test_cancel_and_undo_are_logged():
    clinic = new_clinic("Root#2027!")
    root = clinic.login("root", "Root#2027!")
    assert root is not None
    clinic.add_user(
        root,
        "ana",
        "Ana",
        "ana@mail.cr",
        Role.CLIENT,
        "password1",
    )
    when = datetime(2027, 3, 1, 9)
    clinic.book_appointment(root, "ana", when)
    clinic.cancel_appointment(root, when)
    clinic.undo(root)
    assert clinic.book.appointments_of("ana") == [when]
    assert [e.description for e in clinic.log.all()][-2:] == [
        "canceled 2027-03-01 09:00",
        "undid: cancel 2027-03-01 09:00",
    ]
    with pytest.raises(PermissionError):
        clinic.undo(client("ana"))


def test_only_known_clients_get_appointments():
    clinic = new_clinic("Root#2027!")
    root = clinic.login("root", "Root#2027!")
    assert root is not None
    with pytest.raises(ValueError):
        clinic.book_appointment(
            root, "nobody", datetime(2027, 3, 1, 9)
        )
    assert clinic.book.all() == []


def test_super_admin_stays_and_pages_start_at_one():
    clinic = new_clinic("Root#2027!")
    with pytest.raises(PermissionError):
        clinic.users.remove("root")
    assert len(clinic.users) == 1
    for number, size in [(0, 2), (1, 0)]:
        with pytest.raises(ValueError):
            clinic.users.page(number, size)


def test_only_registered_clients_check_in():
    clinic = new_clinic("Root#2027!")
    with pytest.raises(ValueError):
        clinic.check_in("nobody")
    clinic.check_in("root")
    assert clinic.log.all()[-1].description == "checked in"


def test_slots_reject_zero_minutes():
    with pytest.raises(ValueError):
        ClinicHours(minutes=0).slots(date(2027, 3, 1))
