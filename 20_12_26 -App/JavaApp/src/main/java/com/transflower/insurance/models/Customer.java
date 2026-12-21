package com.transflower.insurance.models;

import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;

public class Customer {
    private final int customerId;
    private final String name;
    private final String email;
    private final List<Policy> policies = new ArrayList<>();
    private final List<Claim> claims = new ArrayList<>();

    public Customer(int customerId, String name, String email) {
        this.customerId = customerId;
        this.name = name;
        this.email = email;
    }

    public int getCustomerId() {
        return customerId;
    }

    public String getName() {
        return name;
    }

    public String getEmail() {
        return email;
    }

    public List<Policy> getPolicies() {
        return policies;
    }

    public List<Claim> getClaims() {
        return claims;
    }

    public void purchasePolicy(Policy policy) {
        if (policy.getCustomerId() != customerId) {
            throw new IllegalArgumentException("Policy belongs to another customer.");
        }
        policies.add(policy);
        System.out.printf("%s purchased policy %d%n", name, policy.getPolicyId());
    }

    public Claim submitClaim(Policy policy, BigDecimal amount, String reason) {
        if (!policies.contains(policy)) {
            throw new IllegalArgumentException("Customer does not own this policy.");
        }
        if (!"Active".equals(policy.getStatus())) {
            throw new IllegalArgumentException("Policy is not active.");
        }
        if (amount.signum() <= 0 || amount.compareTo(policy.getCoverage()) > 0) {
            throw new IllegalArgumentException("Invalid claim amount.");
        }

        Claim claim = new Claim(claims.size() + 1, this, policy, amount, reason);
        claims.add(claim);
        System.out.printf("Claim %d submitted successfully.%n", claim.getClaimId());
        return claim;
    }

    public void display() {
        System.out.println("Customer ID: " + customerId);
        System.out.println("Name: " + name);
        System.out.println("Email: " + email);
        System.out.println("Policies: " + policies.size());
        System.out.println("Claims: " + claims.size());
    }
}
