namespace _13_CommonMistakesExercise;

internal class Program
{
    private static void Main()
    {
        int score = 75;
        int age = 20;

        Console.WriteLine("Common Operator Mistakes");

        // Mistake 1: Using = instead of == inside a comparison.
        // if (score = 75)
        // {
        //     Console.WriteLine("This is incorrect.");
        // }
        // Correct: use == when you want to compare two values.
        Console.WriteLine($"Correct comparison (score == 75): {score == 75}");

        // Mistake 2: Forgetting operator precedence.
        // A beginner might expect 20 here, but multiplication runs first.
        // int confusingTotal = 2 + 3 * 4;
        int clearTotal = (2 + 3) * 4;
        Console.WriteLine($"Correct use of parentheses ((2 + 3) * 4): {clearTotal}");

        // Mistake 3: Using || when && is needed for a range check.
        // bool validWorkingAge = age >= 18 || age <= 65;
        // The line above is almost always true because only one side needs to match.
        bool validWorkingAge = age >= 18 && age <= 65;
        Console.WriteLine($"Correct range check (age >= 18 && age <= 65): {validWorkingAge}");
    }
}
