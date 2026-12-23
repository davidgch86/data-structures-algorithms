namespace Dsa.Chapter01;

/// <summary>
/// Values, decisions, loops and methods (section 1.3).
/// </summary>
public static class Basics
{
    public static double Average(IReadOnlyList<double> values)
    {
        if (values.Count == 0)
            throw new ArgumentException(
                "values must not be empty",
                nameof(values)
            );
        double sum = 0;
        foreach (double value in values)
            sum += value;
        return sum / values.Count;
    }

    public static string GradeLabel(int score)
    {
        if (score >= 90)
            return "excellent";
        else if (score >= 70)
            return "pass";
        else
            return "fail";
    }

    public static int CountEven(IEnumerable<int> numbers)
    {
        int count = 0;
        foreach (int n in numbers)
        {
            if (n % 2 == 0)
                count++;
        }
        return count;
    }

    public static List<int> Countdown(int start)
    {
        var result = new List<int>();
        while (start > 0)
        {
            result.Add(start);
            start--;
        }
        return result;
    }
}
