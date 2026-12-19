// Collection Expression Arguments(with(...))
// Pass constructor or factory arguments—such as comparers or initial
// capacities—as the first element inside a C# collection expression
// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/collection-expressions

namespace ModernDotNET.Features;

public class CollectionExpressionDemo:MainDemo
{
    public new void Run()
    {

        // Examples from https://github.com/georgekobaidze/dotnet11-playground
        // Thanks to https://github.com/georgekobaidze

        // 1. A case-insensitive set
        Console.WriteLine("1. Case-insensitive set");

        HashSet<string> tags = [with(StringComparer.OrdinalIgnoreCase), "dotnet", "DotNet", "DOTNET", "csharp"];

        Console.WriteLine($"   Count: {tags.Count}"); // 2
        Console.WriteLine($"   Tags: {string.Join(", ", tags)}");
        Console.WriteLine();

        // -----------------------------------------------------------------------------

        // 2. Preallocating capacity
        Console.WriteLine("2. Preallocated capacity");

        string[] seed = ["one", "two", "three"];
        List<string> names = [with(capacity: 100), .. seed];

        Console.WriteLine($"   Count: {names.Count}, Capacity: {names.Capacity}");
        Console.WriteLine();

        // -----------------------------------------------------------------------------

        // 3. A custom sort order (descending)
        Console.WriteLine("3. Custom sort order");

        SortedSet<int> scores = [with(Comparer<int>.Create((a, b) => b.CompareTo(a))), 42, 7, 99, 15];

        Console.WriteLine($"   Scores: {string.Join(", ", scores)}"); // 99, 42, 15, 7
        Console.WriteLine();

        // -----------------------------------------------------------------------------

        // 4. Before C# 15, for comparison
        Console.WriteLine("4. The old way");

        var oldTags = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "dotnet", "DotNet", "DOTNET", "csharp" };
        var oldNames = new List<string>(capacity: 100);
        oldNames.AddRange(seed);

        Console.WriteLine($"   Old tags count: {oldTags.Count}, old names capacity: {oldNames.Capacity}");

        EndDemo();
    }
}
