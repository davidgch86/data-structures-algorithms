"""Every snippet of appendix A that prints something."""

import tempfile
from datetime import date, datetime, timedelta
from pathlib import Path

from dsa.appendix_a.clinic import Clinic, new_clinic
from dsa.appendix_a.records import Measurement
from dsa.appendix_a.users import Role

start = datetime(2027, 3, 1, 7, 55)
ticks = iter(range(1_000))


# a fake clock: one minute per event
def clock() -> datetime:
    return start + timedelta(minutes=next(ticks))


clinic = new_clinic("Root#2027!", clock)
root = clinic.login("root", "Root#2027!")
assert root is not None
admin = clinic.add_user(
    root,
    "marta",
    "Marta Solís",
    "marta@clinic.cr",
    Role.ADMIN,
    "Marta#2027",
)
for name in ["ana", "luis", "sofia"]:
    clinic.add_user(
        admin,
        name,
        name.title(),
        f"{name}@mail.cr",
        Role.CLIENT,
        f"{name}-pass-1",
    )
print([u.username for u in clinic.users.page(2, 2)])
# ['ana', 'luis']
print(clinic.login("ana", "wrong") is None)
# True

ana = clinic.login("ana", "ana-pass-1")
assert ana is not None
monday = date(2027, 3, 1)
clinic.book_appointment(ana, "ana", datetime(2027, 3, 1, 9))
clinic.book_appointment(admin, "luis", datetime(2027, 3, 1, 10))
print(
    len(clinic.book.free_slots(monday)),
    clinic.book.appointments_of("ana"),
)
# 8 [datetime.datetime(2027, 3, 1, 9, 0)]
try:
    clinic.book_appointment(
        ana, "luis", datetime(2027, 3, 1, 11)
    )
except PermissionError as error:
    print(error)
    # a client can only book for themselves
print(clinic.undo(admin))
# Change(action='book', when=datetime.datetime(2027, 3, 1, 10,
# 0), client='luis')

for day, weight, fat in [
    (date(2027, 1, 4), 72.0, 31.5),
    (date(2027, 3, 1), 68.5, 28.0),
    # the dates arrive out of order
    (date(2027, 2, 1), 70.2, 29.8),
]:
    clinic.check_in("ana")
    clinic.attend_next(
        admin, Measurement(day, weight, fat, 30.0, 52.0)
    )
clinic.check_in("luis")
clinic.check_in("sofia")
print(
    clinic.attend_next(
        admin, Measurement(monday, 80.0, 22.0, 38.0, 58.0)
    )
)
# luis
record = clinic.records["ana"]
print([m.day.isoformat() for m in record.history()])
# ['2027-01-04', '2027-02-01', '2027-03-01']
print(record.progress())
# {'weight': -3.5, 'fat': -3.5, 'muscle': 0.0, 'water': 0.0}
print("\n".join(record.chart("weight", 20)))
# 2027-01-04 #################### 72.0
# 2027-02-01 ########## 70.2
# 2027-03-01 # 68.5

events = clinic.log.between(
    datetime(2027, 3, 1, 8), datetime(2027, 3, 1, 8, 4)
)
print(
    [
        f"{e.when:%H:%M} {e.user}: {e.description}"
        for e in events
    ]
)
# ['08:00 ana: login failed', '08:01 ana: login ok',
#  '08:02 ana: booked 2027-03-01 09:00 for ana',
#  '08:03 marta: booked 2027-03-01 10:00 for luis', '08:04
#  marta: undid: book 2027-03-01 10:00']
print(len(clinic.log), clinic.log.height())
# 19 5

# the whole journey: sign up, book, get attended, restart
clinic.add_user(
    admin,
    "carla",
    "Carla Mora",
    "carla@mail.cr",
    Role.CLIENT,
    "carla-pass-1",
)
carla = clinic.login("carla", "carla-pass-1")
assert carla is not None
clinic.book_appointment(carla, "carla", datetime(2027, 3, 2, 8))
clinic.check_in("carla")
tuesday = date(2027, 3, 2)
# Sofia arrived first, so she is attended before Carla
for weight in [58.0, 64.0]:
    print(
        clinic.attend_next(
            admin,
            Measurement(tuesday, weight, 27.0, 33.0, 55.0),
        )
    )
# sofia
# carla
with tempfile.TemporaryDirectory() as folder:
    path = Path(folder) / "clinic.json"
    clinic.save(path)
    # close the program and open it again
    again = Clinic.load(path)
carla = again.login("carla", "carla-pass-1")
when = again.book.appointments_of("carla")[0]
visit = again.records["carla"].history()[0]
print(carla is not None, f"{when:%Y-%m-%d %H:%M}", visit.weight)
# True 2027-03-02 08:00 64.0
