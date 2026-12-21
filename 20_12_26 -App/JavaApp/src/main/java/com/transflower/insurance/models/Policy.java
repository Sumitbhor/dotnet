package com.transflower.insurance.models;

import java.math.BigDecimal;
import java.math.RoundingMode;

public abstract class Policy {
    private final int policyId;
    private final int customerId;
    private final BigDecimal premium;
    private final BigDecimal coverage;
    private String status = "Active";

    protected Policy(int policyId, int customerId, String premium, String coverage) {
        this.policyId = policyId;
        this.customerId = customerId;
        this.premium = new BigDecimal(premium);
        this.coverage = new BigDecimal(coverage);
    }

    public int getPolicyId() {
        return policyId;
    }

    public int getCustomerId() {
        return customerId;
    }

    public BigDecimal getPremium() {
        return premium;
    }

    public BigDecimal getCoverage() {
        return coverage;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public BigDecimal calculatePremium() {
        return premium.setScale(2, RoundingMode.HALF_UP);
    }

    public void display() {
        System.out.printf("Policy ID : %d%n", policyId);
        System.out.printf("Customer  : %d%n", customerId);
        System.out.printf("Premium   : ₹%,.2f%n", premium);
        System.out.printf("Coverage  : ₹%,.2f%n", coverage);
        System.out.println("Status    : " + status);
    }
}
