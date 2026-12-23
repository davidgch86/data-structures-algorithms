using Dsa.AppendixA;

var start = new DateTime(2027, 3, 1, 7, 55, 0);
int ticks = 0;
// a fake clock: one minute per event
DateTime Clock() => start.AddMinutes(ticks++);

var clinic = Clinic.New("Root#2027!", Clock);
var root = clinic.Login("root", "Root#2027!")!;
var admin = clinic.AddUser(
    root,
    "marta",
    "Marta Solís",
    "marta@clinic.cr",
    Role.Admin,
    "Marta#2027"
);
foreach (string name in new[] { "ana", "luis", "sofia" })
    clinic.AddUser(
        admin,
        name,
        char.ToUpper(name[0]) + name[1..],
        $"{name}@mail.cr",
        Role.Client,
        $"{name}-pass-1"
    );
var page = clinic.Users.Page(2, 2).Select(u => u.Username);
Console.WriteLine(string.Join(", ", page));
// ana, luis
Console.WriteLine(clinic.Login("ana", "wrong") is null);
// True

var ana = clinic.Login("ana", "ana-pass-1")!;
var monday = new DateOnly(2027, 3, 1);
clinic.BookAppointment(
    ana,
    "ana",
    new DateTime(2027, 3, 1, 9, 0, 0)
);
clinic.BookAppointment(
    admin,
    "luis",
    new DateTime(2027, 3, 1, 10, 0, 0)
);
var anaTimes = clinic
    .Book.AppointmentsOf("ana")
    .Select(d => $"{d:yyyy-MM-dd HH:mm}");
Console.WriteLine(
    $"{clinic.Book.FreeSlots(monday).Count} "
        + string.Join(", ", anaTimes)
);
// 8 2027-03-01 09:00
try
{
    clinic.BookAppointment(
        ana,
        "luis",
        new DateTime(2027, 3, 1, 11, 0, 0)
    );
}
catch (UnauthorizedAccessException error)
{
    Console.WriteLine(error.Message);
    // A client can only book for themselves.
}
var undone = clinic.Undo(admin);
Console.WriteLine(
    $"{undone.Action} {undone.When:yyyy-MM-dd HH:mm} "
        + $"{undone.Client}"
);
// book 2027-03-01 10:00 luis

(DateOnly Day, double Weight, double Fat)[] visits =
[
    (new(2027, 1, 4), 72.0, 31.5),
    (new(2027, 3, 1), 68.5, 28.0),
    (new(2027, 2, 1), 70.2, 29.8),
];
// the dates arrive out of order
foreach (var (day, weight, fat) in visits)
{
    clinic.CheckIn("ana");
    clinic.AttendNext(
        admin,
        new Measurement(day, weight, fat, 30.0, 52.0)
    );
}
clinic.CheckIn("luis");
clinic.CheckIn("sofia");
Console.WriteLine(
    clinic.AttendNext(
        admin,
        new Measurement(monday, 80.0, 22.0, 38.0, 58.0)
    )
);
// luis

var record = clinic.Records["ana"];
var days = record.History().Select(m => $"{m.Day:yyyy-MM-dd}");
Console.WriteLine(string.Join(", ", days));
// 2027-01-04, 2027-02-01, 2027-03-01
Console.WriteLine(
    string.Join(
        ", ",
        record.Progress().Select(p => $"{p.Key}={p.Value}")
    )
);
// weight=-3.5, fat=-3.5, muscle=0, water=0
Console.WriteLine(
    string.Join("\n", record.Chart("weight", 20))
);
// 2027-01-04 #################### 72.0
// 2027-02-01 ########## 70.2
// 2027-03-01 # 68.5

var events = clinic.Log.Between(
    new DateTime(2027, 3, 1, 8, 0, 0),
    new DateTime(2027, 3, 1, 8, 4, 0)
);
foreach (var e in events)
    Console.WriteLine(
        $"{e.When:HH:mm} {e.User}: {e.Description}"
    );
// 08:00 ana: login failed
// 08:01 ana: login ok
// 08:02 ana: booked 2027-03-01 09:00 for ana
// 08:03 marta: booked 2027-03-01 10:00 for luis
// 08:04 marta: undid: book 2027-03-01 10:00
Console.WriteLine($"{clinic.Log.Count} {clinic.Log.Height}");
// 19 5

// the whole journey: sign up, book, get attended, restart
clinic.AddUser(
    admin,
    "carla",
    "Carla Mora",
    "carla@mail.cr",
    Role.Client,
    "carla-pass-1"
);
var carla = clinic.Login("carla", "carla-pass-1")!;
clinic.BookAppointment(
    carla,
    "carla",
    new DateTime(2027, 3, 2, 8, 0, 0)
);
clinic.CheckIn("carla");
var tuesday = new DateOnly(2027, 3, 2);
// Sofia arrived first, so she is attended before Carla
foreach (double weight in new[] { 58.0, 64.0 })
    Console.WriteLine(
        clinic.AttendNext(
            admin,
            new Measurement(tuesday, weight, 27.0, 33.0, 55.0)
        )
    );
// sofia
// carla
string path = Path.Combine(
    Path.GetTempPath(),
    $"clinic-{Guid.NewGuid()}.json"
);
clinic.Save(path);
// close the program and open it again
var again = Clinic.Load(path);
File.Delete(path);
carla = again.Login("carla", "carla-pass-1");
var when = again.Book.AppointmentsOf("carla")[0];
var visit = again.Records["carla"].History()[0];
Console.WriteLine(
    $"{carla is not null} {when:yyyy-MM-dd HH:mm} "
        + $"{visit.Weight}"
);
// True 2027-03-02 08:00 64
