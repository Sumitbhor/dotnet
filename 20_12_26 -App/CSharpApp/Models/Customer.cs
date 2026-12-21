namespace CSApp.Models;

public sealed class Customer
{
    public int CustomerId { get; }
    public string Name { get; }
    public string Email { get; }
    public List<Policy> Policies { get; } = [];
    public List<Claim> Claims { get; } = [];

    public Customer(int customerId, string name, string email)
    {
        CustomerId = customerId;
        Name = name;
        Email = email;
    }

    public void PurchasePolicy(Policy policy)
    {
        if (policy.CustomerId != CustomerId)
        {
            throw new InvalidOperationException("Policy belongs to another customer.");
        }

        Policies.Add(policy);
        Console.WriteLine($"{Name} purchased policy {policy.PolicyId}");
    }

    public Claim SubmitClaim(Policy policy, decimal amount, string reason)
    {
        if (!Policies.Contains(policy))
        {
            throw new InvalidOperationException("Customer does not own this policy.");
        }

        if (policy.Status != "Active")
        {
            throw new InvalidOperationException("Policy is not active.");
        }

        if (amount <= 0 || amount > policy.Coverage)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Invalid claim amount.");
        }

        var claim = new Claim(Claims.Count + 1, this, policy, amount, reason);
        Claims.Add(claim);
        Console.WriteLine($"Claim {claim.ClaimId} submitted successfully.");
        return claim;
    }

    public void Display()
    {
        Console.WriteLine($"Customer ID: {CustomerId}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Email: {Email}");
        Console.WriteLine($"Policies: {Policies.Count}");
        Console.WriteLine($"Claims: {Claims.Count}");
    }
}
