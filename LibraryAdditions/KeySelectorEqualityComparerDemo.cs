// Key-selector equality comparers
// Create a comparer from a key selector and reuse it with LINQ operators.
namespace ModernDotNET.LibraryAdditions;

internal class KeySelectorEqualityComparerDemo : MainDemo
{
    private sealed record User(string Name, string? Email);

    public new void Run()
    {
        User[] users =
        [
            new("Ada", "ada@example.com"),
            new("Ada duplicate", "ADA@example.com"),
            new("Grace", "grace@example.com")
        ];

        var caseInsensitiveByEmail = EqualityComparer<User>.Create(
            user => user.Email,
            StringComparer.OrdinalIgnoreCase);

        var uniqueUsers = users.Distinct(caseInsensitiveByEmail);
        Console.WriteLine("Distinct users by email:");
        foreach (var user in uniqueUsers)
        {
            Console.WriteLine($"{user.Name}: {user.Email}");
        }

        var groups = users.GroupBy(user => user, caseInsensitiveByEmail);
        Console.WriteLine("Users grouped by email:");
        foreach (var group in groups)
        {
            Console.WriteLine($"{group.Key.Email}: {string.Join(", ", group.Select(user => user.Name))}");
        }

        EndDemo();
    }
}