namespace _06_PrefixVsPostfix;

internal class Program
{
    private static void Main()
    {
        int i = 5;

        Console.WriteLine("Prefix vs Postfix Increment");
        Console.WriteLine($"Starting value of i: {i}");

        // Postfix uses the current value first, then increases it.
        int postfixResult = i++;
        Console.WriteLine($"Result of i++: {postfixResult}");
        Console.WriteLine($"Value of i after i++: {i}");

        i = 5;

        // Prefix increases the value first, then uses the new value.
        int prefixResult = ++i;
        Console.WriteLine($"Result of ++i: {prefixResult}");
        Console.WriteLine($"Value of i after ++i: {i}");
    }
}
