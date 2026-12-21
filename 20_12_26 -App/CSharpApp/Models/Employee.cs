namespace CSApp.Models;

public abstract class Employee
{
    public int EmployeeId { get; }
    public string Name { get; }

    protected Employee(int employeeId, string name)
    {
        EmployeeId = employeeId;
        Name = name;
    }

    public void Display()
    {
        Console.WriteLine($"Employee ID: {EmployeeId}");
        Console.WriteLine($"Name: {Name}");
    }
}

public sealed class Agent : Employee
{
    public Agent(int employeeId, string name) : base(employeeId, name) { }

    public void SellPolicy(Customer customer, Policy policy)
    {
        customer.PurchasePolicy(policy);
        Console.WriteLine($"{Name} sold policy {policy.PolicyId}");
    }
}

public sealed class Manager : Employee
{
    public Manager(int employeeId, string name) : base(employeeId, name) { }

    public void ApproveClaim(Claim claim)
    {
        if (claim.Status == "Assessed")
        {
            claim.Status = "Approved";
            Console.WriteLine($"Manager {Name} approved claim.");
        }
        else
        {
            Console.WriteLine("Claim must be assessed first.");
        }
    }
}

public sealed class ClaimsOfficer : Employee
{
    public ClaimsOfficer(int employeeId, string name) : base(employeeId, name) { }

    public void AssessClaim(Claim claim)
    {
        if (claim.Status == "Submitted")
        {
            claim.Status = "Assessed";
            Console.WriteLine($"Claims Officer {Name} assessed claim.");
        }
        else
        {
            Console.WriteLine("Claim cannot be assessed in its current state.");
        }
    }
}
