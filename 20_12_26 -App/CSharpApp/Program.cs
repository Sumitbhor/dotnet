using CSApp.Models;
using CSApp.Services;

Console.WriteLine("Welcome to Transflower Insurance Corporation");

// # Steps
// 1. Create Customer
var customer = new Customer(101, "Rahul", "rahul@gmail.com");

// 2. Create Employees
var agent = new Agent(201, "Amit");
var manager = new Manager(202, "Priya");
var officer = new ClaimsOfficer(203, "Sneha");

// 3. Create Insurance Policies
var life = new LifePolicy(1001, 101, 10000m, 1000000m);
var health = new HealthPolicy(1002, 101, 5000m, 500000m);
var motor = new MotorPolicy(1003, 101, 3000m, 200000m);

// 4. Agent sells policies
agent.SellPolicy(customer, life);
agent.SellPolicy(customer, health);
agent.SellPolicy(customer, motor);

// 5. Demonstrate Polymorphism
Console.WriteLine("\n--- PREMIUM CALCULATION ---");
Policy[] policies = [life, health, motor];
foreach (var policy in policies)
{
    Console.WriteLine($"Policy {policy.PolicyId}: ₹{policy.CalculatePremium():N2}");
}

// 6. Customer submits a claim
var claim = customer.SubmitClaim(life, 78000m, "Medical and family emergency");

// 7. Process claim
var payment = new InsuranceService().ProcessClaim(officer, manager, claim);

// 8. Display final details
customer.Display();
claim.Display();
payment?.Display();
