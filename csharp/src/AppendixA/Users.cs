using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Dsa.Chapter09;

namespace Dsa.AppendixA;

public enum Role
{
    SuperAdmin,
    Admin,
    Client,
}

public sealed class User(
    string username,
    string name,
    string email,
    Role role,
    string passwordHash
)
{
    public string Username { get; } = username;
    public string Name { get; set; } = name;
    public string Email { get; set; } = email;
    public Role Role { get; } = role;
    public string PasswordHash { get; set; } = passwordHash;
}

public static class Passwords
{
    // slow on purpose: guessing gets expensive
    public const int Iterations = 100_000;

    /// <summary>
    /// Never store the password itself: store a random salt and
    /// a slow hash of both.
    /// </summary>
    public static string Hash(
        string password,
        byte[]? salt = null
    )
    {
        salt ??= RandomNumberGenerator.GetBytes(16);
        byte[] digest = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            32
        );
        string saltHex = Convert.ToHexStringLower(salt);
        string digestHex = Convert.ToHexStringLower(digest);
        return $"{saltHex}${digestHex}";
    }

    public static bool Verify(string password, string stored)
    {
        string saltHex = stored.Split('$')[0];
        string candidate = Hash(
            password,
            Convert.FromHexString(saltHex)
        );
        // takes the same time, match or not
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(candidate),
            Encoding.UTF8.GetBytes(stored)
        );
    }
}

/// <summary>
/// CRUD over a singly linked list (chapter 9). Finding a user
/// is O(n).
/// </summary>
public partial class UserRegistry
{
    public static readonly Dictionary<Role, string[]> Menus =
        new()
        {
            [Role.SuperAdmin] =
            [
                "users",
                "settings",
                "event log",
                "backup",
            ],
            [Role.Admin] =
            [
                "users",
                "appointments",
                "waiting room",
                "records",
                "event log",
            ],
            [Role.Client] =
            [
                "my appointments",
                "my progress",
                "my account",
            ],
        };

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex Email();

    private readonly SinglyLinkedList<User> users = new();

    public int Count => users.Count;

    public List<User> All() => [.. users];

    public User Add(
        string username,
        string name,
        string email,
        Role role,
        string password
    )
    {
        if (
            string.IsNullOrWhiteSpace(username)
            || string.IsNullOrWhiteSpace(name)
        )
            throw new ArgumentException(
                "Username and name are required."
            );
        if (!Email().IsMatch(email))
            throw new ArgumentException(
                $"Invalid email: {email}"
            );
        if (password.Length < 8)
            throw new ArgumentException(
                "The password needs at least 8 characters."
            );
        var user = new User(
            username,
            name,
            email,
            role,
            Passwords.Hash(password)
        );
        Restore(user);
        return user;
    }

    /// <summary>
    /// Add a user that already has a password hash, for example
    /// when loading a file.
    /// </summary>
    public void Restore(User user)
    {
        if (Find(user.Username) is not null)
            throw new ArgumentException(
                $"User {user.Username} already exists."
            );
        users.AddLast(user);
    }
    // O(n): walk the list
    public User? Find(string username)
    {
        foreach (var user in users)
            if (user.Username == username)
                return user;
        return null;
    }

    public bool Remove(string username)
    {
        if (Find(username) is not User user)
            return false;
        if (user.Role == Role.SuperAdmin)
            throw new UnauthorizedAccessException(
                "The super admin cannot be removed."
            );
        return users.Remove(user);
    }

    public bool ChangePassword(
        string username,
        string oldPassword,
        string newPassword
    )
    {
        if (
            Authenticate(username, oldPassword) is not User user
        )
            return false;
        if (newPassword.Length < 8)
            throw new ArgumentException(
                "The password needs at least 8 characters."
            );
        user.PasswordHash = Passwords.Hash(newPassword);
        return true;
    }

    public User? Authenticate(
        string username,
        string password
    ) =>
        Find(username) is User user
        && Passwords.Verify(password, user.PasswordHash)
            ? user
            : null;

    /// <summary>
    /// Pages count from 1. A linked list has no indexes, so we
    /// walk past the earlier pages.
    /// </summary>
    public List<User> Page(int number, int size)
    {
        if (number < 1 || size < 1)
            throw new ArgumentException(
                "Pages and sizes start at 1."
            );
        return [.. users.Skip((number - 1) * size).Take(size)];
    }
}
