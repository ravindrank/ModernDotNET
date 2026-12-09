using System.Buffers;
using System.Text;

namespace ModernDotNET.LibraryAdditions;

internal class MemoryStreamAdaptersDemo : MainDemo
{
    private sealed class BufferSegment : ReadOnlySequenceSegment<byte>
    {
        public BufferSegment(ReadOnlyMemory<byte> memory) => Memory = memory;

        public BufferSegment Append(ReadOnlyMemory<byte> memory)
        {
            var next = new BufferSegment(memory)
            {
                RunningIndex = RunningIndex + Memory.Length
            };
            Next = next;
            return next;
        }
    }

    public new void Run()
    {
        string jsonPayload = "{\"id\": 42, \"status\": \"ready\"}";
        using Stream stringStream = new StringStream(jsonPayload, Encoding.UTF8);
        using (var reader = new StreamReader(stringStream, Encoding.UTF8))
        {
            Console.WriteLine($"StringStream: {reader.ReadToEnd()}");
        }

        ReadOnlyMemory<byte> rawBytes = "Hello .NET 11"u8.ToArray();
        using Stream readOnlyStream = new ReadOnlyMemoryStream(rawBytes);
        using (var reader = new StreamReader(readOnlyStream, Encoding.UTF8))
        {
            Console.WriteLine($"ReadOnlyMemoryStream: {reader.ReadToEnd()}");
        }

        byte[] fixedBuffer = new byte[64];
        using var writableStream = new WritableMemoryStream(fixedBuffer);
        writableStream.Write("Direct write"u8);
        Console.WriteLine($"WritableMemoryStream: {Encoding.UTF8.GetString(fixedBuffer, 0, (int)writableStream.Position)}");

        var first = new BufferSegment("Segmented "u8.ToArray());
        var last = first.Append("sequence"u8.ToArray());
        var sequence = new ReadOnlySequence<byte>(first, 0, last, last.Memory.Length);
        using Stream sequenceStream = new ReadOnlySequenceStream(sequence);
        using (var reader = new StreamReader(sequenceStream, Encoding.UTF8))
        {
            Console.WriteLine($"ReadOnlySequenceStream: {reader.ReadToEnd()}");
        }

        EndDemo();
    }
}