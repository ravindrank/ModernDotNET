using System;
using System.Collections.Generic;
using System.Text;
// Extension Indexers
// Using C#'s extension block syntax, you can add indexers to types or interfaces you don't own
// https://dev.to/georgekobaidze/c-15-unpacked-extension-indexers-or-how-to-teach-old-types-new-tricks-2epa

namespace ModernDotNET.Features;

public static class SequenceExtensions
{
    extension<T>(IEnumerable<T> source)
    {
        public T this[int index] => source.ElementAt(index);
    }
}

public class ExtensionIndexersDemo:MainDemo
{
    public new void Run()
    {
        // Usage
        IEnumerable<string> languages = ["C#", "F#", "VB"];
        string first = languages[0]; // "C#"

        Console.WriteLine($"First Item: {first}");

        EndDemo();
    }
}
