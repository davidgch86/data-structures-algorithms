namespace Dsa.AppendixA.Tests;

public class ClinicTests
{
    private static User Client(string name) =>
        new(name, name, $"{name}@mail.cr", Role.Client, "");

    [Fact]
    public void PasswordsAreSaltedAndVerified()
    {
        string first = Passwords.Hash("same-password"),
            second = Passwords.Hash("same-password");
        // different salts
        Assert.NotEqual(first, second);
        Assert.True(Passwords.Verify("same-password", first));
        Assert.False(Passwords.Verify("other-password", first));
        Assert.Equal(
            Passwords.Hash("x", new byte[16]),
            Passwords.Hash("x", new byte[16])
        );
    }

    [Fact]
    public void RegistryCrudAndPages()
    {
        var users = new UserRegistry();
        foreach (char c in "abcde")
            users.Add(
                $"{c}",
                $"{char.ToUpper(c)}",
                $"{c}@mail.cr",
                Role.Client,
                "password1"
            );
        Assert.Equal(
            ["e"],
            users.Page(3, 2).Select(u => u.Username)
        );
        Assert.Empty(users.Page(4, 2));
        Assert.Throws<ArgumentException>(() =>
            users.Add(
                "a",
                "A",
                "a@mail.cr",
                Role.Client,
                "password1"
            )
        );
        Assert.Throws<ArgumentException>(() =>
            users.Add(
                "f",
                "F",
                "not-an-email",
                Role.Client,
                "password1"
            )
        );
        Assert.True(
            users.ChangePassword(
                "b",
                "password1",
                "new-password"
            )
        );
        Assert.NotNull(users.Authenticate("b", "new-password"));
        Assert.True(users.Remove("c"));
        Assert.False(users.Remove("c"));
        Assert.Equal(4, users.Count);
    }

    [Fact]
    public void SlotsFollowTheClinicHours()
    {
        var hours = new ClinicHours
        {
            Opens = new(8, 0),
            Closes = new(12, 30),
            Minutes = 90,
        };
        Assert.Equal(
            [8, 9, 11],
            hours
                .Slots(new DateOnly(2027, 3, 1))
                .Select(s => s.Hour)
        );
        // Saturday
        Assert.Empty(hours.Slots(new DateOnly(2027, 3, 6)));
    }

    [Fact]
    public void BookCancelAndUndo()
    {
        var book = new AppointmentBook();
        var ana = Client("ana");
        var when = new DateTime(2027, 3, 2, 8, 0, 0);
        book.Book(ana, "ana", when);
        Assert.Throws<ArgumentException>(() =>
            book.Book(ana, "ana", when)
        );
        Assert.Throws<ArgumentException>(() =>
            book.Book(
                ana,
                "ana",
                new DateTime(2027, 3, 2, 18, 0, 0)
            )
        );
        Assert.Throws<UnauthorizedAccessException>(() =>
            book.Cancel(Client("luis"), when)
        );
        book.Cancel(ana, when);
        Assert.Empty(book.AppointmentsOf("ana"));
        // undo the cancel
        book.Undo();
        Assert.Equal([when], book.AppointmentsOf("ana"));
        // undo the booking
        book.Undo();
        Assert.Empty(book.All());
        Assert.Throws<InvalidOperationException>(() =>
            book.Undo()
        );
    }

    [Fact]
    public void WaitingRoomIsFirstInFirstOut()
    {
        var room = new WaitingRoom();
        foreach (
            string name in new[] { "ana", "luis", "sofia" }
        )
            room.CheckIn(name);
        Assert.Equal(
            ["ana", "luis", "sofia"],
            [
                room.AttendNext(),
                room.AttendNext(),
                room.AttendNext(),
            ]
        );
    }

    [Fact]
    public void MeasurementsAreValidatedAndSortedByDate()
    {
        Assert.Throws<ArgumentException>(() =>
            new Measurement(new(2027, 1, 1), 70, 120, 30, 50)
        );
        var record = new ClientRecord("ana");
        foreach (int day in new[] { 5, 1, 3 })
            record.Add(
                new Measurement(
                    new(2027, 1, day),
                    70 - day,
                    30,
                    30,
                    50
                )
            );
        Assert.Equal(
            [1, 3, 5],
            record.History().Select(m => m.Day.Day)
        );
        Assert.Equal(-4, record.Progress()["weight"]);
    }

    [Fact]
    public void EventLogRangeSearch()
    {
        int tick = 0;
        var log = new EventLog(() =>
            new DateTime(2027, 1, 1, 8, tick++, 0)
        );
        for (int i = 0; i < 20; i++)
            log.Record("ana", $"event {i}");
        var found = log.Between(
            new DateTime(2027, 1, 1, 8, 5, 0),
            new DateTime(2027, 1, 1, 8, 9, 0)
        );
        Assert.Equal(
            Enumerable.Range(5, 5).Select(i => $"event {i}"),
            found.Select(e => e.Description)
        );
        // AVL: about log2(20)
        Assert.True(log.Height <= 5);
    }

    [Fact]
    public void SaveAndLoadKeepEverything()
    {
        var clinic = Clinic.New("Root#2027!");
        var root = clinic.Login("root", "Root#2027!")!;
        Assert.Throws<UnauthorizedAccessException>(() =>
            clinic.AddUser(
                root,
                "boss",
                "Boss",
                "boss@mail.cr",
                Role.SuperAdmin,
                "password1"
            )
        );
        var ana = clinic.AddUser(
            root,
            "ana",
            "Ana",
            "ana@mail.cr",
            Role.Client,
            "password1"
        );
        clinic.BookAppointment(
            ana,
            "ana",
            new DateTime(2027, 3, 1, 9, 0, 0)
        );
        clinic.CheckIn("ana");
        clinic.AttendNext(
            root,
            new Measurement(new(2027, 3, 1), 70, 30, 30, 50)
        );
        string path = Path.Combine(
            Path.GetTempPath(),
            $"clinic-test-{Guid.NewGuid()}.json"
        );
        try
        {
            clinic.Save(path);
            var again = Clinic.Load(path);
            Assert.NotNull(again.Login("ana", "password1"));
            Assert.Equal(
                [new DateTime(2027, 3, 1, 9, 0, 0)],
                again.Book.AppointmentsOf("ana")
            );
            Assert.Single(again.Records["ana"].History());
            // plus the new login
            Assert.Equal(clinic.Log.Count + 1, again.Log.Count);
            // loading is not undoable
            Assert.Throws<InvalidOperationException>(() =>
                again.Book.Undo()
            );
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void ExamplesProgramRunsTheBookScenario()
    {
        var clinic = Clinic.New("Root#2027!");
        Assert.Equal(
            ["users", "settings", "event log", "backup"],
            Clinic.Menu(clinic.Login("root", "Root#2027!")!)
        );
    }

    private static Measurement OnDay(
        int day,
        double weight = 70,
        double fat = 30,
        string note = ""
    ) => new(new(2027, 1, day), weight, fat, 30, 50, note);

    [Fact]
    public void SameDayMeasurementsKeepTheirArrivalOrder()
    {
        var record = new ClientRecord("ana");
        record.Add(OnDay(1, 72));
        record.Add(OnDay(1, 70, note: "before lunch"));
        record.Add(OnDay(1, 70, note: "after lunch"));
        Assert.Equal(
            ["", "before lunch", "after lunch"],
            record.History().Select(m => m.Note)
        );
        Assert.Equal(-2, record.Progress()["weight"]);
    }

    [Fact]
    public void ChartStartsAtTheLowestValue()
    {
        var record = new ClientRecord("ana");
        record.Add(OnDay(1, 72.0));
        record.Add(OnDay(2, 70.2));
        record.Add(OnDay(3, 68.5));
        Assert.Equal(
            [20, 10, 1],
            record
                .Chart("weight", 20)
                .Select(line => line.Split(' ')[1].Length)
        );
    }

    [Fact]
    public void ChartOfEqualValuesHasFullBars()
    {
        var record = new ClientRecord("ana");
        record.Add(OnDay(1, fat: 0));
        record.Add(OnDay(2, fat: 0));
        Assert.Equal(
            ["2027-01-01 ### 0.0", "2027-01-02 ### 0.0"],
            record.Chart("fat", 3)
        );
        Assert.Empty(new ClientRecord("luis").Chart("fat"));
    }

    [Fact]
    public void CancelAndUndoAreLogged()
    {
        var clinic = Clinic.New("Root#2027!");
        var root = clinic.Login("root", "Root#2027!")!;
        clinic.AddUser(
            root,
            "ana",
            "Ana",
            "ana@mail.cr",
            Role.Client,
            "password1"
        );
        var when = new DateTime(2027, 3, 1, 9, 0, 0);
        clinic.BookAppointment(root, "ana", when);
        clinic.CancelAppointment(root, when);
        clinic.Undo(root);
        Assert.Equal([when], clinic.Book.AppointmentsOf("ana"));
        Assert.Equal(
            [
                "canceled 2027-03-01 09:00",
                "undid: cancel 2027-03-01 09:00",
            ],
            clinic
                .Log.All()
                .TakeLast(2)
                .Select(e => e.Description)
        );
        Assert.Throws<UnauthorizedAccessException>(() =>
            clinic.Undo(Client("ana"))
        );
    }

    [Fact]
    public void OnlyKnownClientsGetAppointments()
    {
        var clinic = Clinic.New("Root#2027!");
        var root = clinic.Login("root", "Root#2027!")!;
        Assert.Throws<ArgumentException>(() =>
            clinic.BookAppointment(
                root,
                "nobody",
                new DateTime(2027, 3, 1, 9, 0, 0)
            )
        );
        Assert.Empty(clinic.Book.All());
    }

    [Fact]
    public void SuperAdminStaysAndPagesStartAtOne()
    {
        var clinic = Clinic.New("Root#2027!");
        Assert.Throws<UnauthorizedAccessException>(() =>
            clinic.Users.Remove("root")
        );
        Assert.Equal(1, clinic.Users.Count);
        Assert.Throws<ArgumentException>(() =>
            clinic.Users.Page(0, 2)
        );
        Assert.Throws<ArgumentException>(() =>
            clinic.Users.Page(1, 0)
        );
    }

    [Fact]
    public void OnlyRegisteredClientsCheckIn()
    {
        var clinic = Clinic.New("Root#2027!");
        Assert.Throws<ArgumentException>(
            () => clinic.CheckIn("nobody")
        );
        clinic.CheckIn("root");
        Assert.Equal(
            "checked in",
            clinic.Log.All()[^1].Description
        );
    }

    [Fact]
    public void SlotsRejectZeroMinutes() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () =>
                new ClinicHours { Minutes = 0 }.Slots(
                    new DateOnly(2027, 3, 1)
                )
        );
}
