package com.transflower.insurance.models;

public class Manager extends Employee {
    public Manager(int employeeId, String name) {
        super(employeeId, name);
    }

    public void approveClaim(Claim claim) {
        if ("Assessed".equals(claim.getStatus())) {
            claim.setStatus("Approved");
            System.out.println("Manager " + getName() + " approved claim.");
        } else {
            System.out.println("Claim must be assessed first.");
        }
    }
}
