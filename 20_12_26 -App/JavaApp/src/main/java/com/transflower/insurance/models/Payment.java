package com.transflower.insurance.models;

import java.math.BigDecimal;

public class Payment {
    private final int paymentId;
    private final Claim claim;
    private final BigDecimal amount;
    private String status = "Pending";

    public Payment(int paymentId, Claim claim, BigDecimal amount) {
        this.paymentId = paymentId;
        this.claim = claim;
        this.amount = amount;
    }

    public int getPaymentId() {
        return paymentId;
    }

    public Claim getClaim() {
        return claim;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public String getStatus() {
        return status;
    }

    public boolean processPayment() {
        if (!"Approved".equals(claim.getStatus())) {
            System.out.println("Payment cannot be processed.");
            return false;
        }
        if (amount.compareTo(claim.getAmount()) > 0) {
            System.out.println("Payment exceeds approved claim amount.");
            return false;
        }

        status = "Completed";
        System.out.printf("Payment of ₹%,.2f completed.%n", amount);
        return true;
    }

    public void display() {
        System.out.println("\n--- PAYMENT DETAILS ---");
        System.out.println("Payment ID: " + paymentId);
        System.out.println("Claim ID: " + claim.getClaimId());
        System.out.printf("Amount: ₹%,.2f%n", amount);
        System.out.println("Status: " + status);
    }
}
