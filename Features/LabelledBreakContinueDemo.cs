// Labeled break and continue
// Target an outer loop directly by name to exit or skip iterations
// without helper boolean flags or goto statement
// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-15.0/labeled-break-continue

namespace ModernDotNET.Features;

public class LabelledBreakContinueDemo:MainDemo
{
    public new void Run()
    {
        int[,] matrix = { { 1, 2, 3 }, { 4, 99, 6 }, { 7, 8, 9 } };

        outerLoop:
            for (int row = 0; row < matrix.GetLength(0); row++)
            {
                for (int col = 0; col < matrix.GetLength(1); col++)
                {
                    if (matrix[row, col] == 99)
                    {
                        Console.WriteLine($"Found target at [{row}, {col}]");
                        break outerLoop; // Exits both loops immediately
                    }
                }
            }

        EndDemo();
    }
}
