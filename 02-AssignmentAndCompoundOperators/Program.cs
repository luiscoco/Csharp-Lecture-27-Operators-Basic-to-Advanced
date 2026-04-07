namespace _02_AssignmentAndCompoundOperators;

internal class Program
{
    private static void Main()
    {
        int value = 10;

        // = stores a value in a variable.
        value = 10;
        Console.WriteLine($"After = 10: {value}");

        // += adds the right value, then stores the new total back into the same variable.
        value += 5;
        Console.WriteLine($"After += 5: {value}");

        // -= subtracts the right value, then stores the result back into the same variable.
        value -= 3;
        Console.WriteLine($"After -= 3: {value}");

        // *= multiplies the current value, then stores the result back into the same variable.
        value *= 2;
        Console.WriteLine($"After *= 2: {value}");
    }
}
