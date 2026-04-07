namespace _05_IncrementAndDecrement;

internal class Program
{
    private static void Main()
    {
        int counter = 10;

        Console.WriteLine("Increment and Decrement");
        Console.WriteLine($"Starting value: {counter}");

        // ++ increases the value by 1.
        counter++;
        Console.WriteLine($"After ++ : {counter}");

        // -- decreases the value by 1.
        counter--;
        Console.WriteLine($"After -- : {counter}");

        counter--;
        Console.WriteLine($"After another -- : {counter}");
    }
}
