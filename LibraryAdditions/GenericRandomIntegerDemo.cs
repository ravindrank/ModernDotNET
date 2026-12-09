// Generic random integers
// Random.NextInteger<T> supports integer types beyond int and long.
// https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-11/overview

namespace ModernDotNET.LibraryAdditions;

internal class GenericRandomIntegerDemo : MainDemo
{
    public new void Run()
    {
        long randomId = Random.Shared.NextInteger<long>(100_000, 999_999);
        byte randomByte = Random.Shared.NextInteger<byte>(10, 200);
        Int128 randomWideValue = Random.Shared.NextInteger<Int128>(0, (Int128)1_000_000_000_000);

        Console.WriteLine($"Random long ID: {randomId}");
        Console.WriteLine($"Random byte: {randomByte}");
        Console.WriteLine($"Random Int128: {randomWideValue}");

        EndDemo();
    }
}