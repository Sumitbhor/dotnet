package com.transflower.insurance.models;

import java.math.BigDecimal;

public class Claim {
    private final int claimId;
    private final Customer customer;
    private final Policy policy;
    private final BigDecimal amount;
    private final String reason;
    private String status = "Submitted";

    public Claim(int claimId, Customer customer, Policy policy, BigDecimal amount, String reason) {
        this.claimId = claimId;
        this.customer = customer;
        this.policy = policy;
        this.amount = amount;
        this.reason = reason;
    }

    public int getClaimId() {
        return claimId;
    }

    public Customer getCustomer() {
        return customer;
    }

    public Policy getPolicy() {
        return policy;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public String getReason() {
        return reason;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public void display() {
        System.out.println("\n--- CLAIM DETAILS ---");
        System.out.println("Claim ID: " + claimId);
        System.out.println("Customer: " + customer.getName());
        System.out.println("Policy: " + policy.getPolicyId());
        System.out.printf("Amount: ₹%,.2f%n", amount);
        System.out.println("Reason: " + reason);
        System.out.println("Status: " + status);
    }
}
