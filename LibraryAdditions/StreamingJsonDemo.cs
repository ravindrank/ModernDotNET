// Streaming JSON & JSON Lines (JsonSerializer.SerializeAsyncEnumerable)
// .NET 11 introduces JsonSerializer.SerializeAsyncEnumerable to serialize an IAsyncEnumerable<T> directly to a Stream or PipeWriter:
// • topLevelValues: false(Default).Streams items as a single standard JSON array ([...]).
// • topLevelValues: true.Streams items as JSON Lines(JSONL)—writing each object compactly on its own line separated by \n, ignoring WriteIndented
// https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-11/libraries

using System.Text;
using System.Text.Json;

namespace ModernDotNET.LibraryAdditions;

internal class StreamingJsonDemo : MainDemo
{
    private sealed record SensorReading(string SensorId, double Temperature);

    public async Task RunAsync()
    {
        await using var jsonArrayStream = new MemoryStream();
        await JsonSerializer.SerializeAsyncEnumerable(jsonArrayStream, StreamReadingsAsync());
        Console.WriteLine($"JSON array: {ReadUtf8(jsonArrayStream)}");

        await using var jsonLinesStream = new MemoryStream();
        await JsonSerializer.SerializeAsyncEnumerable(
            jsonLinesStream,
            StreamReadingsAsync(),
            topLevelValues: true,
            options: new JsonSerializerOptions { WriteIndented = true });
        Console.WriteLine("JSON Lines:");
        Console.WriteLine(ReadUtf8(jsonLinesStream));

        EndDemo();
    }

    private static async IAsyncEnumerable<SensorReading> StreamReadingsAsync()
    {
        yield return new SensorReading("sensor-1", 21.5);
        await Task.Yield();
        yield return new SensorReading("sensor-2", 22.8);
    }

    private static string ReadUtf8(MemoryStream stream)
    {
        stream.Position = 0;
        using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
        return reader.ReadToEnd();
    }
}