namespace _01_ArithmeticOperatorsBasics;

internal class Program
{
    private static void Main()
    {
        int a = 17;
        int b = 5;

        // + adds two numbers together.
        int addition = a + b;

        // - subtracts the right value from the left value.
        int subtraction = a - b;

        // * multiplies two numbers.
        int multiplication = a * b;

        // / divides the left value by the right value.
        // Because these are integers, the result keeps only the whole-number part.
        int division = a / b;

        // % returns the remainder after division.
        int modulus = a % b;

        Console.WriteLine("Arithmetic Operators Basics");
        Console.WriteLine($"a = {a}, b = {b}");
        Console.WriteLine($"Addition (+): {addition}");
        Console.WriteLine($"Subtraction (-): {subtraction}");
        Console.WriteLine($"Multiplication (*): {multiplication}");
        Console.WriteLine($"Division (/): {division}");
        Console.WriteLine($"Modulus (%): {modulus}");
    }
}
