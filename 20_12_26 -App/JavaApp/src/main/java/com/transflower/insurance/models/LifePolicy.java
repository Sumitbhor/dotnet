package com.transflower.insurance.models;

import java.math.BigDecimal;
import java.math.RoundingMode;

public class LifePolicy extends Policy {
    public LifePolicy(int policyId, int customerId, String premium, String coverage) {
        super(policyId, customerId, premium, coverage);
    }

    @Override
    public BigDecimal calculatePremium() {
        return getPremium().multiply(new BigDecimal("1.10"))
                .setScale(2, RoundingMode.HALF_UP);
    }
}
