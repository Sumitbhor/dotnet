package com.transflower.insurance.services;

import com.transflower.insurance.models.Claim;
import com.transflower.insurance.models.ClaimsOfficer;
import com.transflower.insurance.models.Manager;
import com.transflower.insurance.models.Payment;

import java.util.ArrayList;
import java.util.List;

public class InsuranceService {
    private final List<Payment> payments = new ArrayList<>();

    public List<Payment> getPayments() {
        return payments;
    }

    public Payment processClaim(ClaimsOfficer claimsOfficer, Manager manager, Claim claim) {
        claimsOfficer.assessClaim(claim);
        manager.approveClaim(claim);

        if (!"Approved".equals(claim.getStatus())) {
            return null;
        }

        Payment payment = new Payment(payments.size() + 1, claim, claim.getAmount());
        if (!payment.processPayment()) {
            return null;
        }

        payments.add(payment);
        return payment;
    }
}
