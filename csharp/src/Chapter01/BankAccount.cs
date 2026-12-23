namespace Dsa.Chapter01;

/// <summary>Errors and exceptions (section 1.7).</summary>
public sealed class BankAccount(
    string owner,
    decimal balance = 0
)
{
    public string Owner { get; } = owner;
    public decimal Balance { get; private set; } =
        balance < 0
            ? throw new ArgumentOutOfRangeException(
                nameof(balance)
            )
            : balance;

    public void Deposit(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(
            amount
        );
        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(
            amount
        );
        if (amount > Balance)
            throw new InvalidOperationException(
                "Insufficient funds."
            );
        Balance -= amount;
    }
}
