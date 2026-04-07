namespace _04_LogicalOperators;

internal class Program
{
    private static void Main()
    {
        bool hasEmailVerified = true;
        bool hasPaidSubscription = false;

        // && returns true only when both conditions are true.
        bool canAccessPremiumWithAnd = hasEmailVerified && hasPaidSubscription;

        // || returns true when at least one condition is true.
        bool canAccessSupportWithOr = hasEmailVerified || hasPaidSubscription;

        // ! reverses a boolean value.
        bool isSubscriptionMissing = !hasPaidSubscription;

        Console.WriteLine("Logical Operators");
        Console.WriteLine($"hasEmailVerified = {hasEmailVerified}");
        Console.WriteLine($"hasPaidSubscription = {hasPaidSubscription}");
        Console.WriteLine($"AND (&&): {canAccessPremiumWithAnd}");
        Console.WriteLine($"OR (||): {canAccessSupportWithOr}");
        Console.WriteLine($"NOT (!): {isSubscriptionMissing}");
    }
}
