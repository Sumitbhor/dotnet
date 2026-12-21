namespace CSApp.Models;

public sealed class Claim
{
    public int ClaimId { get; }
    public Customer Customer { get; }
    public Policy Policy { get; }
    public decimal Amount { get; }
    public string Reason { get; }
    public string Status { get; set; } = "Submitted";

    public Claim(int claimId, Customer customer, Policy policy, decimal amount, string reason)
    {
        ClaimId = claimId;
        Customer = customer;
        Policy = policy;
        Amount = amount;
        Reason = reason;
    }

    public void Display()
    {
        Console.WriteLine("\n--- CLAIM DETAILS ---");
        Console.WriteLine($"Claim ID: {ClaimId}");
        Console.WriteLine($"Customer: {Customer.Name}");
        Console.WriteLine($"Policy: {Policy.PolicyId}");
        Console.WriteLine($"Amount: ₹{Amount:N2}");
        Console.WriteLine($"Reason: {Reason}");
        Console.WriteLine($"Status: {Status}");
    }
}
