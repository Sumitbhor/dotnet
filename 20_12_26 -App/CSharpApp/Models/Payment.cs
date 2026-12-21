namespace CSApp.Models;

public sealed class Payment
{
    public int PaymentId { get; }
    public Claim Claim { get; }
    public decimal Amount { get; }
    public string Status { get; private set; } = "Pending";

    public Payment(int paymentId, Claim claim, decimal amount)
    {
        PaymentId = paymentId;
        Claim = claim;
        Amount = amount;
    }

    public bool ProcessPayment()
    {
        if (Claim.Status != "Approved")
        {
            Console.WriteLine("Payment cannot be processed.");
            return false;
        }

        if (Amount > Claim.Amount)
        {
            Console.WriteLine("Payment exceeds approved claim amount.");
            return false;
        }

        Status = "Completed";
        Console.WriteLine($"Payment of ₹{Amount:N2} completed.");
        return true;
    }

    public void Display()
    {
        Console.WriteLine("\n--- PAYMENT DETAILS ---");
        Console.WriteLine($"Payment ID: {PaymentId}");
        Console.WriteLine($"Claim ID: {Claim.ClaimId}");
        Console.WriteLine($"Amount: ₹{Amount:N2}");
        Console.WriteLine($"Status: {Status}");
    }
}
