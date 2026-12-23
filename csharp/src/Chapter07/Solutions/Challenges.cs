namespace Dsa.Chapter07.Solutions;

/// <summary>Chapter 7 challenges.</summary>
public static class Challenges
{
    /// <summary>
    /// Estimated probability that at least two of the people
    /// share a birthday.
    /// </summary>
    public static double BirthdayProbability(
        int people,
        int trials,
        Random rng
    )
    {
        int shared = 0;
        for (int t = 0; t < trials; t++)
        {
            var days = new HashSet<int>();
            for (int p = 0; p < people; p++)
                days.Add(rng.Next(365));
            if (days.Count < people)
                shared++;
        }
        return (double)shared / trials;
    }
    /// <summary>
    /// k values chosen uniformly from a stream whose length is
    /// unknown in advance.
    /// </summary>
    public static List<int> ReservoirSample(
        IEnumerable<int> stream,
        int k,
        Random rng
    )
    {
        var sample = new List<int>();
        int seen = 0;
        foreach (int value in stream)
        {
            seen++;
            if (sample.Count < k)
                sample.Add(value);
            else
            {
                // keep the new value with probability k / seen
                int j = rng.Next(seen);
                if (j < k)
                    sample[j] = value;
            }
        }
        return sample;
    }
    /// <summary>
    /// Fraction of games won when the player always switches
    /// (or always stays).
    /// </summary>
    public static double MontyHall(
        int trials,
        bool switchDoor,
        Random rng
    )
    {
        int wins = 0;
        for (int t = 0; t < trials; t++)
        {
            int car = rng.Next(3),
                pick = rng.Next(3);
            int opened = Enumerable
                .Range(0, 3)
                .First(d => d != car && d != pick);
            if (switchDoor)
                pick = Enumerable
                    .Range(0, 3)
                    .First(d => d != pick && d != opened);
            if (pick == car)
                wins++;
        }
        return (double)wins / trials;
    }
}
