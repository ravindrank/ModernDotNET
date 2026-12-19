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

            LabelledBreakContinueDemo labelledBreakContinueDemo = new LabelledBreakContinueDemo();
            labelledBreakContinueDemo.Run();

            FullJoinDemo fullJoinDemo = new FullJoinDemo();
            fullJoinDemo.Run();

            EfCore11Demo efCore11Demo = new EfCore11Demo();
            await efCore11Demo.RunAsync();

            EfCore11VectorSearchDemo efCore11VectorSearch = new EfCore11VectorSearchDemo();
            efCore11VectorSearch.Run();

            ZstandardCompressionDemo zstandardCompressionDemo = new ZstandardCompressionDemo();
            zstandardCompressionDemo.Run();

            KeySelectorEqualityComparerDemo keySelectorEqualityComparerDemo = new KeySelectorEqualityComparerDemo();
            keySelectorEqualityComparerDemo.Run();

            GenericRandomIntegerDemo genericRandomIntegerDemo = new GenericRandomIntegerDemo();
            genericRandomIntegerDemo.Run();

            MemoryStreamAdaptersDemo memoryStreamAdaptersDemo = new MemoryStreamAdaptersDemo();
            memoryStreamAdaptersDemo.Run();

            StreamingJsonDemo streamingJsonDemo = new StreamingJsonDemo();
            await streamingJsonDemo.RunAsync();

            JsonClosedHierarchyDemo jsonClosedHierarchyDemo = new JsonClosedHierarchyDemo();
            jsonClosedHierarchyDemo.Run();

            Util.PrintDemoEnd("MainDemo");
        }
    }
}
