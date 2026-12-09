// Collection Expression Arguments(with(...))
// Pass constructor or factory arguments—such as comparers or initial
// capacities—as the first element inside a C# collection expression
// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/collection-expressions

namespace ModernDotNET.Features;

public class CollectionExpressionDemo:MainDemo
{
    public new void Run()
    {

        // Pass an IEqualityComparer<string> to a HashSet
        HashSet<string> tags = [with(StringComparer.OrdinalIgnoreCase), "dotnet", "DOTNET", "csharp"];
        // tags contains 2 items: "dotnet" and "csharp"
        Console.WriteLine($"Tags: {string.Join(", ", tags)}");


        // Pre-allocate initial capacity on a List
        List<int> scores = [with(capacity: 100), 95, 88, 72];
        Console.WriteLine($"Scores: {string.Join(", ", scores)}");

        EndDemo();
    }
}
