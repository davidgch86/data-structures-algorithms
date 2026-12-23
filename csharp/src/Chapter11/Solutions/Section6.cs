namespace Dsa.Chapter11.Solutions;

public sealed record Student(string Name, int Grade);

/// <summary>Section 11.6: sorting in your language.</summary>
public static class Section6
{
    /// <summary>
    /// Highest grade first; ties in alphabetical order.
    /// </summary>
    public static List<Student> ByGradeThenName(
        IEnumerable<Student> students
    ) =>
        [
            .. students
                .OrderByDescending(s => s.Grade)
                .ThenBy(s => s.Name, StringComparer.Ordinal),
        ];
    /// <summary>
    /// Highest grade first; ties keep the order they had,
    /// because OrderBy is stable.
    /// </summary>
    public static List<Student> ByGradeKeepingOrder(
        IEnumerable<Student> students
    ) => [.. students.OrderByDescending(s => s.Grade)];
}
