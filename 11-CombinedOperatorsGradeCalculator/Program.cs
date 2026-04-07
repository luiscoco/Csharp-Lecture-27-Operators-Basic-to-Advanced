namespace _11_CombinedOperatorsGradeCalculator;

internal class Program
{
    private static void Main()
    {
        int score = 86;

        // Nested ternary operators check each condition from left to right.
        // The first true condition decides the final grade.
        string grade = score >= 90 ? "A"
            : score >= 80 ? "B"
            : score >= 70 ? "C"
            : "F";

        Console.WriteLine("Grade Calculator");
        Console.WriteLine($"Score: {score}");
        Console.WriteLine($"Grade: {grade}");
    }
}
