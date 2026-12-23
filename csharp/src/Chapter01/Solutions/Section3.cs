namespace Dsa.Chapter01.Solutions;

/// <summary>
/// Section 1.3: values, decisions, loops and methods.
/// </summary>
public static class Section3
{
    public static List<string> FizzBuzz(int n)
    {
        var result = new List<string>();
        for (int i = 1; i <= n; i++)
        {
            if (i % 15 == 0)
                result.Add("FizzBuzz");
            else if (i % 3 == 0)
                result.Add("Fizz");
            else if (i % 5 == 0)
                result.Add("Buzz");
            else
                result.Add(i.ToString());
        }
        return result;
    }

    public static int SumDigits(int n)
    {
        n = Math.Abs(n);
        int total = 0;
        while (n > 0)
        {
            total += n % 10;
            n /= 10;
        }
        return total;
    }

    public static bool IsLeapYear(int year) =>
        year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);
}
