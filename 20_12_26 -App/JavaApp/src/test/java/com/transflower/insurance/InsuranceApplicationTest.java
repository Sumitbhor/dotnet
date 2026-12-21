package com.transflower.insurance;

import com.transflower.insurance.models.Agent;
import com.transflower.insurance.models.ClaimsOfficer;
import com.transflower.insurance.models.Claim;
import com.transflower.insurance.models.Customer;
import com.transflower.insurance.models.LifePolicy;
import com.transflower.insurance.models.Manager;
import com.transflower.insurance.models.Payment;
import com.transflower.insurance.services.InsuranceService;
import org.junit.jupiter.api.Test;

import java.math.BigDecimal;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNotNull;
import static org.junit.jupiter.api.Assertions.assertThrows;

class InsuranceApplicationTest {
    @Test
    void lifePolicyPremiumUsesTenPercentIncrease() {
        LifePolicy policy = new LifePolicy(1001, 101, "10000", "1000000");
        assertEquals(new BigDecimal("11000.00"), policy.calculatePremium());
    }

    @Test
    void claimIsAssessedApprovedAndPaid() {
        Customer customer = new Customer(101, "Rahul", "rahul@gmail.com");
        LifePolicy policy = new LifePolicy(1001, 101, "10000", "1000000");
        new Agent(201, "Amit").sellPolicy(customer, policy);

        Claim claim = customer.submitClaim(policy, new BigDecimal("78000"),
                "Medical and family emergency");
        Payment payment = new InsuranceService().processClaim(
                new ClaimsOfficer(203, "Sneha"),
                new Manager(202, "Priya"),
                claim);

        assertEquals("Approved", claim.getStatus());
        assertNotNull(payment);
        assertEquals("Completed", payment.getStatus());
    }

    @Test
    void claimAmountCannotExceedCoverage() {
        Customer customer = new Customer(101, "Rahul", "rahul@gmail.com");
        LifePolicy policy = new LifePolicy(1001, 101, "10000", "100000");
        customer.purchasePolicy(policy);

        assertThrows(IllegalArgumentException.class,
                () -> customer.submitClaim(policy, new BigDecimal("100001"), "Over limit"));
    }
}
