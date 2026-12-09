using System.Text.Json;
using System.Text.Json.Serialization;

namespace ModernDotNET.LibraryAdditions;

internal class JsonClosedHierarchyDemo : MainDemo
{
    [JsonPolymorphic(InferClosedTypePolymorphism = true)]
    public closed record class PaymentEvent;

    public sealed record CardCharged(decimal Amount, string Last4) : PaymentEvent;

    public sealed record RefundIssued(decimal Amount, string Reason) : PaymentEvent;

    public new void Run()
    {
        PaymentEvent paymentEvent = new CardCharged(49.99m, "4242");
        string json = JsonSerializer.Serialize(paymentEvent);
        PaymentEvent? roundTripped = JsonSerializer.Deserialize<PaymentEvent>(json);

        Console.WriteLine($"Serialized payment event: {json}");
        Console.WriteLine($"Deserialized subtype: {roundTripped?.GetType().Name}");
        EndDemo();
    }
}