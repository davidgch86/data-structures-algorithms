namespace Dsa.Chapter07.Solutions;

/// <summary>Section 7.1: randomness as a tool.</summary>
public static class Section1
{
    /// <summary>
    /// How many times each sum from 2 to 12 appears when
    /// rolling two dice.
    /// </summary>
    public static Dictionary<int, int> TwoDiceCounts(
        int rolls,
        Random rng
    )
    {
        var counts = Enumerable
            .Range(2, 11)
            .ToDictionary(sum => sum, _ => 0);
        for (int i = 0; i < rolls; i++)
            counts[rng.Next(1, 7) + rng.Next(1, 7)]++;
        return counts;
    }
    /// <summary>
    /// A shuffled copy where every order is equally likely.
    /// </summary>
    public static List<int> FisherYates(
        IEnumerable<int> values,
        Random rng
    )
    {
        var result = values.ToList();
        for (int i = result.Count - 1; i > 0; i--)
        {
            // any position from 0 to i, i included
            int j = rng.Next(i + 1);
            (result[i], result[j]) = (result[j], result[i]);
        }
        return result;
    }
}
