// LINQ FullJoin &Tuple - Returning Joins
// .NET 11 adds FullJoin across Enumerable, Queryable, and AsyncEnumerable to perform
// full outer joins—keeping unmatched items from both collections as null (or default).
// Existing Join and GroupJoin methods also gain overloads that return tuples directly
// without needing a result selector
// https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-11/libraries

namespace ModernDotNET.LibraryAdditions
{
    internal class FullJoinDemo : MainDemo
    {
        public new void Run()
        {
            var products = new List<(string Name, string? Category)>
                {
                    ("Laptop", "Electronics"),
                    ("Desk Lamp", null)
                };

                            var categories = new List<(string Name, string Description)>
                {
                    ("Electronics", "Devices and gadgets"),
                    ("Furniture", "Home and office")
                };

            // Full outer join: keeps unmatched rows on both sides
            var fullJoined = products.FullJoin(
                categories,
                p => p.Category,
                c => c.Name);

            foreach (var (product, category) in fullJoined)
            {
                Console.WriteLine($"{product.Name ?? "(none)"} -> {category.Description ?? "(none)"}");
            }
            // Output:
            // Laptop -> Devices and gadgets
            // Desk Lamp -> (none)
            // (none) -> Home and office

            // Tuple-returning inner Join (no resultSelector lambda required)
            var innerJoined = products.Join(categories, p => p.Category, c => c.Name);

            EndDemo();

        }
    }
}
