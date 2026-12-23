"""Section 1.7: errors and exceptions."""

from dsa.chapter01.bank_account import BankAccount


def parse_age(text: str) -> int:
    try:
        age = int(text.strip())
    except ValueError:
        raise ValueError(f"not a number: {text!r}") from None
    if not 0 <= age <= 150:
        raise ValueError(f"age out of range: {age}")
    return age


def transfer(
    source: BankAccount, target: BankAccount, amount: float
) -> None:
    # raises before anything changes if it fails
    source.withdraw(amount)
    target.deposit(amount)
