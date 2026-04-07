namespace _07_TernaryOperator;

internal class Program
{
    private static void Main()
    {
        int age = 16;

        // The ternary operator works like a short if-else expression.
        // If the condition is true, it uses the value before the colon.
        // If the condition is false, it uses the value after the colon.
        string result = age >= 18 ? "Adult" : "Minor";

        Console.WriteLine("Ternary Operator");
        Console.WriteLine($"Age: {age}");
        Console.WriteLine($"Result: {result}");
    }
}
