using Dsa.Chapter10;

namespace Dsa.AppendixA;

/// <summary>The super admin can change all of this.</summary>
public sealed class ClinicHours
{
    public TimeOnly Opens { get; init; } = new(8, 0);
    public TimeOnly Closes { get; init; } = new(18, 0);
    // length of one appointment
    public int Minutes { get; init; } = 60;
    public DayOfWeek[] Workdays { get; init; } =
    [
        DayOfWeek.Monday,
        DayOfWeek.Tuesday,
        DayOfWeek.Wednesday,
        DayOfWeek.Thursday,
        DayOfWeek.Friday,
    ];

    public List<DateTime> Slots(DateOnly day)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(Minutes, 1);
        var result = new List<DateTime>();
        if (!Workdays.Contains(day.DayOfWeek))
            return result;
        var step = TimeSpan.FromMinutes(Minutes);
        var current = day.ToDateTime(Opens);
        var end = day.ToDateTime(Closes);
        while (current + step <= end)
        {
            result.Add(current);
            current += step;
        }
        return result;
    }
}
// "book" or "cancel"
public sealed record Change(
    string Action,
    DateTime When,
    string Client
);

public sealed record Appointment(DateTime When, string Client);

/// <summary>
/// Bookings live in a dictionary; every change goes on a stack
/// so it can be undone.
/// </summary>
public class AppointmentBook(ClinicHours? hours = null)
{
    // slot -> client
    private readonly Dictionary<DateTime, string> booked = [];
    private readonly LinkedStack<Change> history = new();

    public ClinicHours Hours { get; set; } =
        hours ?? new ClinicHours();

    public List<DateTime> FreeSlots(DateOnly day) =>
        [
            .. Hours
                .Slots(day)
                .Where(slot => !booked.ContainsKey(slot)),
        ];

    public void Book(User by, string client, DateTime when)
    {
        if (by.Role == Role.Client && by.Username != client)
            throw new UnauthorizedAccessException(
                "A client can only book for themselves."
            );
        if (
            !Hours
                .Slots(DateOnly.FromDateTime(when))
                .Contains(when)
        )
            throw new ArgumentException(
                $"{when:yyyy-MM-dd HH:mm} is outside clinic "
                    + "hours."
            );
        if (!booked.TryAdd(when, client))
            throw new ArgumentException(
                $"{when:yyyy-MM-dd HH:mm} is already taken."
            );
        history.Push(new Change("book", when, client));
    }

    public void Cancel(User by, DateTime when)
    {
        if (!booked.TryGetValue(when, out string? client))
            throw new KeyNotFoundException(
                "There is no appointment at "
                    + $"{when:yyyy-MM-dd HH:mm}."
            );
        if (by.Role == Role.Client && by.Username != client)
            throw new UnauthorizedAccessException(
                "A client can only cancel their own "
                    + "appointments."
            );
        booked.Remove(when);
        history.Push(new Change("cancel", when, client));
    }

    /// <summary>
    /// Loading a file is not a change the user can undo, so it
    /// skips the stack.
    /// </summary>
    public void Restore(DateTime when, string client) =>
        booked[when] = client;

    /// <summary>
    /// Pop the last change and do the opposite. O(1).
    /// </summary>
    public Change Undo()
    {
        var change = history.Pop();
        if (change.Action == "book")
            booked.Remove(change.When);
        else
            booked[change.When] = change.Client;
        return change;
    }

    public List<DateTime> AppointmentsOf(string client) =>
        [
            .. booked
                .Where(pair => pair.Value == client)
                .Select(pair => pair.Key)
                .Order(),
        ];

    public List<Appointment> All() =>
        [
            .. booked
                .OrderBy(pair => pair.Key)
                .Select(pair => new Appointment(
                    pair.Key,
                    pair.Value
                )),
        ];
}
