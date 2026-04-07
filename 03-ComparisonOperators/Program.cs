namespace _03_ComparisonOperators;

internal class Program
{
    private static void Main()
    {
        int age = 18;

        // Comparison operators are commonly used in decisions,
        // such as checking whether a user can vote, drive, or log in.
        Console.WriteLine("Comparison Operators");
        Console.WriteLine($"age = {age}");
        Console.WriteLine($"age == 18: {age == 18}");
        Console.WriteLine($"age != 21: {age != 21}");
        Console.WriteLine($"age > 16: {age > 16}");
        Console.WriteLine($"age < 30: {age < 30}");
        Console.WriteLine($"age >= 18: {age >= 18}");
        Console.WriteLine($"age <= 17: {age <= 17}");
    }
}
