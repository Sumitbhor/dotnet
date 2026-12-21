package com.transflower.insurance.models;

public class Agent extends Employee {
    public Agent(int employeeId, String name) {
        super(employeeId, name);
    }

    public void sellPolicy(Customer customer, Policy policy) {
        customer.purchasePolicy(policy);
        System.out.printf("%s sold policy %d%n", getName(), policy.getPolicyId());
    }
}
