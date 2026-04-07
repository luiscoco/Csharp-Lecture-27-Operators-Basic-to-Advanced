namespace _09_BitwiseOperators;

internal class Program
{
    private static void Main()
    {
        int left = 12;
        int right = 10;

        // 12 in binary is 1100.
        // 10 in binary is 1010.
        // & keeps a bit as 1 only when both bits are 1.
        int andResult = left & right;

        // | keeps a bit as 1 when either bit is 1.
        int orResult = left | right;

        // ^ keeps a bit as 1 when the bits are different.
        int xorResult = left ^ right;

        Console.WriteLine("Bitwise Operators");
        Console.WriteLine($"left = {left}, right = {right}");
        Console.WriteLine($"AND (&): {andResult}");
        Console.WriteLine($"OR (|): {orResult}");
        Console.WriteLine($"XOR (^): {xorResult}");
    }
}
