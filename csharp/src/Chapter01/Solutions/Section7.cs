namespace Dsa.Chapter01.Solutions;

/// <summary>Section 1.7: errors and exceptions.</summary>
public static class Section7
{
    public static int ParseAge(string text)
    {
        if (!int.TryParse(text.Trim(), out int age))
            throw new FormatException(
                $"Not a number: '{text}'."
            );
        if (age is < 0 or > 150)
            throw new ArgumentOutOfRangeException(
                nameof(text),
                $"Age out of range: {age}."
            );
        return age;
    }

    public static void Transfer(
        BankAccount source,
        BankAccount target,
        decimal amount
    )
    {
        // throws before anything changes if it fails
        source.Withdraw(amount);
        target.Deposit(amount);
    }
}
