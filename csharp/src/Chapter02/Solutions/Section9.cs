namespace Dsa.Chapter02.Solutions;

/// <summary>Section 2.9: the doubling test.</summary>
public static class Section9
{
    public static Dictionary<
        string,
        List<double>
    > CompareDuplicateChecks(int start = 500, int rounds = 4) =>
        new()
        {
            ["HasDuplicates"] = Timing.DoublingRatios(
                d => Algorithms.HasDuplicates(d),
                start,
                rounds
            ),
            ["HasDuplicatesFast"] = Timing.DoublingRatios(
                d => Algorithms.HasDuplicatesFast(d),
                start * 100,
                rounds
            ),
        };
}
