namespace _10_OperatorPrecedence;

internal class Program
{
    private static void Main()
    {
        // Multiplication happens before addition when no parentheses are used.
        int withoutParentheses = 2 + 3 * 4;

        // Parentheses force the addition to happen first.
        int withParentheses = (2 + 3) * 4;

        Console.WriteLine("Operator Precedence");
        Console.WriteLine($"Without parentheses (2 + 3 * 4): {withoutParentheses}");
        Console.WriteLine($"With parentheses ((2 + 3) * 4): {withParentheses}");
    }
}
