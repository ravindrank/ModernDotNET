// Closed Class Hierarchies
// The closed modifier restricts direct inheritance to the current assembly and implicitly
// makes the base class abstract, allowing exhaustive switch expressions across class hierarchies

namespace ModernDotNET.Features;

internal class ClosedClassDemo:MainDemo
{
    public new void Run()
    {
        EndDemo();
    }
}
