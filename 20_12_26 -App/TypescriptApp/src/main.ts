import { Customer } from "./models/customer.ts";
import { Agent, ClaimsOfficer, Manager } from "./models/employee.ts";
import { HealthPolicy, LifePolicy, MotorPolicy } from "./models/policy.ts";
import { InsuranceService } from "./services/insuranceService.ts";
import { formatAmount } from "./utils/formatAmount.ts";



console.log("Welcome to Transflower Insurance Corporation");

// # Steps
// 1. Create Customer
const customer = new Customer(101, "Rahul", "rahul@gmail.com");

// 2. Create Employees
const agent = new Agent(201, "Amit");
const manager = new Manager(202, "Priya");
const officer = new ClaimsOfficer(203, "Sneha");

// 3. Create Insurance Policies
const life = new LifePolicy(1001, 101, 10000, 1000000);
const health = new HealthPolicy(1002, 101, 5000, 500000);
const motor = new MotorPolicy(1003, 101, 3000, 200000);

// 4. Agent sells policies
agent.sellPolicy(customer, life);
agent.sellPolicy(customer, health);
agent.sellPolicy(customer, motor);

// 5. Demonstrate Polymorphism
console.log("\n--- PREMIUM CALCULATION ---");
for (const policy of [life, health, motor]) {
  console.log(`Policy ${policy.policyId}: ₹${formatAmount(policy.calculatePremium())}`);
}

// 6. Customer submits a claim
const claim = customer.submitClaim(life, 78000, "Medical and family emergency");

// 7. Process claim
const payment = new InsuranceService().processClaim(officer, manager, claim);

// 8. Display final details
customer.display();
claim.display();
payment?.display();