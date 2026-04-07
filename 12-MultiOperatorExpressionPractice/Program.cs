namespace _12_MultiOperatorExpressionPractice;

internal class Program
{
    private static void Main()
    {
        int itemPrice = 15;
        int quantity = 4;
        int discount = 10;
        bool isMember = true;

        // Arithmetic operators calculate the order total.
        int total = itemPrice * quantity - discount;

        // total >= 40 is a comparison.
        // quantity > 1 is another comparison.
        // && combines both comparisons with the membership check.
        bool qualifiesForSpecialOffer = total >= 40 && quantity > 1 && isMember;

        Console.WriteLine("Multi-Operator Expression Practice");
        Console.WriteLine($"Item price: {itemPrice}");
        Console.WriteLine($"Quantity: {quantity}");
        Console.WriteLine($"Discount: {discount}");
        Console.WriteLine($"Total: {total}");
        Console.WriteLine($"Qualifies for special offer: {qualifiesForSpecialOffer}");
    }
}
