using Microsoft.VisualBasic;
using System.Runtime.CompilerServices;

namespace ModernDotNET.Features;

// Union Types
// Unions let a single type represent one of several unrelated types, with implicit
// conversions and compiler-enforced exhaustive pattern matching:

public class UnionTypesDemo : MainDemo
{
    public record Customer(int Id, string Name);
    public record CustomerNotFound(int Id);
    public record ValidationError(string Message);
    // Declare the union type
    public union CustomerResult(Customer, CustomerNotFound, ValidationError);

    public CustomerResult GetCustomer(int id)
    {
        if (id <= 0)
            return new ValidationError("ID must be positive."); // Implicit conversion

        return id == 1
            ? new Customer(1, "Ada Lovelace")
            : new CustomerNotFound(id);
    }
    public new void Run()
    {
        // Exhaustive switch without needing a '_' fallback arm
        string message = GetCustomer(1) switch
        {
            Customer c => $"Found: {c.Name}",
            CustomerNotFound(var id) => $"Customer {id} not found",
            ValidationError(var err) => $"Invalid request: {err}"
        };

        Console.WriteLine($"Message:{message}");

        EndDemo();
    }

}
