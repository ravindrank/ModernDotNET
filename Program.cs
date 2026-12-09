using ModernDotNET.Features;
using ModernDotNET.LibraryAdditions;

namespace ModernDotNET
{
    public class Program
    {
        static async Task Main(string[] args)
        {
           
            Util.PrintDemoStart("MainDemo");

            UnionTypesDemo unionTypesDemo = new UnionTypesDemo();
            unionTypesDemo.Run();

            CollectionExpressionDemo collectionExpressionDemo = new CollectionExpressionDemo(); 
            collectionExpressionDemo.Run();

            ExtensionIndexersDemo extensionIndexersDemo = new ExtensionIndexersDemo();
            extensionIndexersDemo.Run();

            ClosedClassDemo closedClassDemo = new ClosedClassDemo();
            closedClassDemo.Run();

            FullJoinDemo fullJoinDemo = new FullJoinDemo();
            fullJoinDemo.Run();

            EfCore11Demo efCore11Demo = new EfCore11Demo();
            await efCore11Demo.RunAsync();

            Util.PrintDemoEnd("MainDemo");
        }
    }
}
