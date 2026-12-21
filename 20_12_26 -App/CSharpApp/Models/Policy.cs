namespace CSApp.Models;

public abstract class Policy
{
    public int PolicyId { get; }
    public int CustomerId { get; }
    protected decimal Premium { get; }
    public decimal Coverage { get; }
    public string Status { get; set; } = "Active";

    protected Policy(int policyId, int customerId, decimal premium, decimal coverage)
    {
        PolicyId = policyId;
        CustomerId = customerId;
        Premium = premium;
        Coverage = coverage;
    }

    public virtual decimal CalculatePremium() => Premium;

    public void Display()
    {
        Console.WriteLine($"Policy ID : {PolicyId}");
        Console.WriteLine($"Customer  : {CustomerId}");
        Console.WriteLine($"Premium   : ₹{Premium:N2}");
        Console.WriteLine($"Coverage  : ₹{Coverage:N2}");
        Console.WriteLine($"Status    : {Status}");
    }
}

public sealed class LifePolicy : Policy
{
    public LifePolicy(int policyId, int customerId, decimal premium, decimal coverage)
        : base(policyId, customerId, premium, coverage) { }

    public override decimal CalculatePremium() => Premium * 1.10m;
}

public sealed class HealthPolicy : Policy
{
    public HealthPolicy(int policyId, int customerId, decimal premium, decimal coverage)
        : base(policyId, customerId, premium, coverage) { }

    public override decimal CalculatePremium() => Premium * 1.15m;
}

public sealed class MotorPolicy : Policy
{
    public MotorPolicy(int policyId, int customerId, decimal premium, decimal coverage)
        : base(policyId, customerId, premium, coverage) { }

    public override decimal CalculatePremium() => Premium * 1.05m;
}
