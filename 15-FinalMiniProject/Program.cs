namespace _15_FinalMiniProject;

internal class Program
{
    private static void Main()
    {
        int correctAnswers = 7;
        int pointsPerAnswer = 10;
        int bonusPoints = 5;
        int passingScore = 70;
        bool attendedReviewSession = true;
        bool paidCourseFee = true;

        // * and + are arithmetic operators used to calculate the final score.
        int totalScore = correctAnswers * pointsPerAnswer + bonusPoints;

        // >= compares the score to the passing requirement.
        bool passedExam = totalScore >= passingScore;

        // && combines multiple requirements into one final decision.
        bool certificateGranted = passedExam && attendedReviewSession && paidCourseFee;

        // The ternary operator picks one message based on the final result.
        string resultMessage = certificateGranted
            ? "Certificate granted"
            : "Certificate not granted";

        Console.WriteLine("Final Real-World Mini Project");
        Console.WriteLine($"Correct answers: {correctAnswers}");
        Console.WriteLine($"Points per answer: {pointsPerAnswer}");
        Console.WriteLine($"Bonus points: {bonusPoints}");
        Console.WriteLine($"Total score: {totalScore}");
        Console.WriteLine($"Passed exam: {passedExam}");
        Console.WriteLine($"Attended review session: {attendedReviewSession}");
        Console.WriteLine($"Paid course fee: {paidCourseFee}");
        Console.WriteLine($"Final result: {resultMessage}");
    }
}
