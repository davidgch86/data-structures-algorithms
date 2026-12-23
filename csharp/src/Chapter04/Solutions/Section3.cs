namespace Dsa.Chapter04.Solutions;

/// <summary>Section 4.3: the fractional knapsack.</summary>
public static class Section3
{
    /// <summary>
    /// Returns (item name, fraction taken) in the order the
    /// items are loaded.
    /// </summary>
    public static List<(
        string Name,
        double Fraction
    )> FractionalPlan(IEnumerable<Item> items, double capacity)
    {
        var plan = new List<(string, double)>();
        foreach (
            Item item in items.OrderByDescending(i => i.Ratio)
        )
        {
            if (capacity <= 0)
                break;
            double taken = Math.Min(item.Weight, capacity);
            plan.Add((item.Name, taken / item.Weight));
            capacity -= taken;
        }
        return plan;
    }
}
