package com.transflower.insurance.models;

public class ClaimsOfficer extends Employee {
    public ClaimsOfficer(int employeeId, String name) {
        super(employeeId, name);
    }

    public void assessClaim(Claim claim) {
        if ("Submitted".equals(claim.getStatus())) {
            claim.setStatus("Assessed");
            System.out.println("Claims Officer " + getName() + " assessed claim.");
        } else {
            System.out.println("Claim cannot be assessed in its current state.");
        }
    }
}
