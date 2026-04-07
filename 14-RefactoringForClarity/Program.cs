namespace _14_RefactoringForClarity;

internal class Program
{
    private static void Main()
    {
        int testScore = 72;
        int bonusPoints = 8;
        int attendanceRate = 93;
        bool submittedProject = true;
        bool hasOutstandingBalance = false;

        // Original long expression: correct, but harder to read at a glance.
        bool originalResult =
            testScore + bonusPoints >= 80 && attendanceRate >= 90 || submittedProject && !hasOutstandingBalance;

        // Refactored version: split the logic into meaningful pieces and use parentheses.
        bool reachedScoreGoal = testScore + bonusPoints >= 80;
        bool hasStrongAttendance = attendanceRate >= 90;
        bool projectRequirementMet = submittedProject && !hasOutstandingBalance;
        bool refactoredResult = (reachedScoreGoal && hasStrongAttendance) || projectRequirementMet;

        Console.WriteLine("Refactoring for Clarity");
        Console.WriteLine($"Original long expression result: {originalResult}");
        Console.WriteLine($"Refactored expression result: {refactoredResult}");
        Console.WriteLine("The refactored version is easier to understand because each rule has a clear name.");
    }
}
