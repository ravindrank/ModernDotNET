using System.IO.Compression;
using System.Text;
// Zstandard Compression (ZstandardStream).
// Compress and decompress data natively without third-party NuGet packages.
namespace ModernDotNET.LibraryAdditions;

internal class ZstandardCompressionDemo : MainDemo
{
    public new void Run()
    {
        byte[] original = Encoding.UTF8.GetBytes(
            string.Concat(Enumerable.Repeat("High-speed Zstandard compression in .NET 11. ", 100)));

        using var output = new MemoryStream();
        using (var zstd = new ZstandardStream(output, CompressionMode.Compress, leaveOpen: true))
        {
            zstd.Write(original);
        }

        output.Position = 0;
        using var decompressed = new MemoryStream();
        using (var zstd = new ZstandardStream(output, CompressionMode.Decompress, leaveOpen: true))
        {
            zstd.CopyTo(decompressed);
        }

        bool roundTripSucceeded = original.SequenceEqual(decompressed.ToArray());
        Console.WriteLine($"Original: {original.Length:N0} bytes");
        Console.WriteLine($"Compressed: {output.Length:N0} bytes ({output.Length / (double)original.Length:P1} of original)");
        Console.WriteLine($"Round trip succeeded: {roundTripSucceeded}");
        EndDemo();
    }
}