namespace _08_NullCoalescingOperators;

internal class Program
{
    private static void Main()
    {
        string? favoriteColor = null;

        Console.WriteLine("Null-Coalescing Operators");
        Console.WriteLine($"Before assignment: {favoriteColor ?? "(null)"}");

        // ?? supplies a default value when the left side is null.
        string displayColor = favoriteColor ?? "Unknown";
        Console.WriteLine($"Using ?? default: {displayColor}");

        // ??= assigns a value only when the variable is currently null.
        favoriteColor ??= "Blue";
        Console.WriteLine($"After ??= assignment: {favoriteColor}");
    }
}
