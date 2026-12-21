package com.transflower.insurance;

import com.transflower.insurance.models.Agent;
import com.transflower.insurance.models.ClaimsOfficer;
import com.transflower.insurance.models.Claim;
import com.transflower.insurance.models.Customer;
import com.transflower.insurance.models.HealthPolicy;
import com.transflower.insurance.models.LifePolicy;
import com.transflower.insurance.models.Manager;
import com.transflower.insurance.models.MotorPolicy;
import com.transflower.insurance.models.Payment;
import com.transflower.insurance.models.Policy;
import com.transflower.insurance.services.InsuranceService;

public class Main {
    public static void main(String[] args) {
        System.out.println("Welcome to Transflower Insurance Corporation");

        // # Steps
        // 1. Create Customer
        Customer customer = new Customer(101, "Rahul", "rahul@gmail.com");

        // 2. Create Employees
        Agent agent = new Agent(201, "Amit");
        Manager manager = new Manager(202, "Priya");
        ClaimsOfficer officer = new ClaimsOfficer(203, "Sneha");

        // 3. Create Insurance Policies
        LifePolicy life = new LifePolicy(1001, 101, "10000", "1000000");
        HealthPolicy health = new HealthPolicy(1002, 101, "5000", "500000");
        MotorPolicy motor = new MotorPolicy(1003, 101, "3000", "200000");

        // 4. Agent sells policies
        agent.sellPolicy(customer, life);
        agent.sellPolicy(customer, health);
        agent.sellPolicy(customer, motor);

        // 5. Demonstrate Polymorphism
        System.out.println("\n--- PREMIUM CALCULATION ---");
        Policy[] policies = { life, health, motor };
        for (Policy policy : policies) {
            System.out.printf("Policy %d: ₹%,.2f%n",
                    policy.getPolicyId(), policy.calculatePremium());
        }

        // 6. Customer submits a claim
        Claim claim = customer.submitClaim(life, new java.math.BigDecimal("78000"),
                "Medical and family emergency");

        // 7. Process claim
        Payment payment = new InsuranceService().processClaim(officer, manager, claim);

        // 8. Display final details
        customer.display();
        claim.display();
        if (payment != null) {
            payment.display();
        }
    }
}
