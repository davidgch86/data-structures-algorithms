namespace Dsa.Chapter02.Solutions;

/// <summary>Section 2.3: counting steps.</summary>
public static class Section3
{
    public static long CountPairChecks(int n)
    {
        long checks = 0;
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
                checks++;
        }
        return checks;
    }

    public static long PairChecksFormula(int n) =>
        (long)n * (n - 1) / 2;

    public static int DigitLoopSteps(int n)
    {
        int steps = 0;
        while (n > 0)
        {
            n /= 10;
            steps++;
        }
        return steps;
    }
}
