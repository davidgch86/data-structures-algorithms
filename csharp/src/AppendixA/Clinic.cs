using System.Text.Json;

namespace Dsa.AppendixA;

public sealed record ClinicFile(
    ClinicHours Hours,
    List<User> Users,
    List<Appointment> Appointments,
    Dictionary<string, List<Measurement>> Records,
    List<Event> Events
);

/// <summary>
/// The clinic: one object that joins every module, logs each
/// action and saves to a file.
/// </summary>
public class Clinic(Func<DateTime>? clock = null)
{
    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
    };

    public UserRegistry Users { get; } = new();
    public AppointmentBook Book { get; } = new();
    public WaitingRoom WaitingRoom { get; } = new();
    public Dictionary<string, ClientRecord> Records { get; } =
    [];
    public EventLog Log { get; } = new(clock);

    /// <summary>
    /// A fresh clinic has only the default super admin, who
    /// registers the first users.
    /// </summary>
    public static Clinic New(
        string superAdminPassword,
        Func<DateTime>? clock = null
    )
    {
        var clinic = new Clinic(clock);
        clinic.Users.Add(
            "root",
            "Super Admin",
            "root@clinic.local",
            Role.SuperAdmin,
            superAdminPassword
        );
        return clinic;
    }

    public User? Login(string username, string password)
    {
        var user = Users.Authenticate(username, password);
        Log.Record(
            username,
            user is null ? "login failed" : "login ok"
        );
        return user;
    }

    public static string[] Menu(User user) =>
        UserRegistry.Menus[user.Role];

    public User AddUser(
        User by,
        string username,
        string name,
        string email,
        Role role,
        string password
    )
    {
        if (by.Role == Role.Client)
            throw new UnauthorizedAccessException(
                "Only administrators manage users."
            );
        if (role == Role.SuperAdmin)
            throw new UnauthorizedAccessException(
                "There is only one super admin."
            );
        var user = Users.Add(
            username,
            name,
            email,
            role,
            password
        );
        Log.Record(by.Username, $"added user {username}");
        return user;
    }

    public void BookAppointment(
        User by,
        string client,
        DateTime when
    )
    {
        if (Users.Find(client) is null)
            throw new ArgumentException(
                $"Unknown client: {client}"
            );
        Book.Book(by, client, when);
        Log.Record(
            by.Username,
            $"booked {when:yyyy-MM-dd HH:mm} for {client}"
        );
    }

    public void CancelAppointment(User by, DateTime when)
    {
        Book.Cancel(by, when);
        Log.Record(
            by.Username,
            $"canceled {when:yyyy-MM-dd HH:mm}"
        );
    }

    /// <summary>
    /// Undo the last booking or cancellation of anyone, so
    /// clients cannot use it.
    /// </summary>
    public Change Undo(User by)
    {
        if (by.Role == Role.Client)
            throw new UnauthorizedAccessException(
                "Only administrators undo changes."
            );
        var change = Book.Undo();
        Log.Record(
            by.Username,
            $"undid: {change.Action} "
                + $"{change.When:yyyy-MM-dd HH:mm}"
        );
        return change;
    }

    public void CheckIn(string client)
    {
        if (Users.Find(client) is null)
            throw new ArgumentException(
                $"Unknown client: {client}"
            );
        WaitingRoom.CheckIn(client);
        Log.Record(client, "checked in");
    }

    public string AttendNext(User by, Measurement measurement)
    {
        if (by.Role == Role.Client)
            throw new UnauthorizedAccessException(
                "Only administrators attend clients."
            );
        string client = WaitingRoom.AttendNext();
        if (!Records.TryGetValue(client, out var record))
            Records[client] = record = new ClientRecord(client);
        record.Add(measurement);
        Log.Record(by.Username, $"attended {client}");
        return client;
    }

    /// <summary>
    /// Write everything at the end of the session. While
    /// running, data lives in the ADTs.
    /// </summary>
    public void Save(string path)
    {
        var file = new ClinicFile(
            Book.Hours,
            Users.All(),
            Book.All(),
            Records.ToDictionary(
                pair => pair.Key,
                pair => pair.Value.History()
            ),
            Log.All()
        );
        File.WriteAllText(
            path,
            JsonSerializer.Serialize(file, Json)
        );
    }

    /// <summary>
    /// Read the file once at the start and rebuild every
    /// structure.
    /// </summary>
    public static Clinic Load(
        string path,
        Func<DateTime>? clock = null
    )
    {
        var file = JsonSerializer.Deserialize<ClinicFile>(
            File.ReadAllText(path)
        )
            ?? throw new InvalidDataException(
                "Empty clinic file."
            );
        var clinic = new Clinic(clock);
        clinic.Book.Hours = file.Hours;
        foreach (var user in file.Users)
            clinic.Users.Restore(user);
        foreach (var appointment in file.Appointments)
            clinic.Book.Restore(
                appointment.When,
                appointment.Client
            );
        foreach (var (client, history) in file.Records)
        {
            var record = clinic.Records[client] =
                new ClientRecord(client);
            foreach (var measurement in history)
                record.Add(measurement);
        }
        foreach (var e in file.Events)
            clinic.Log.Restore(e);
        return clinic;
    }
}
