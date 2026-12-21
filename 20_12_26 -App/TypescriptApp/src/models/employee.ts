import type { Claim } from "./claim.ts";
import type { Customer } from "./customer.ts";
import type { Policy } from "./policy.ts";

export class Employee {
  readonly employeeId: number;
  readonly name: string;

  constructor(employeeId: number, name: string) {
    this.employeeId = employeeId;
    this.name = name;
  }

  display(): void {
    console.log(`Employee ID: ${this.employeeId}`);
    console.log(`Name: ${this.name}`);
  }
}

export class Agent extends Employee {
  sellPolicy(customer: Customer, policy: Policy): void {
    customer.purchasePolicy(policy);
    console.log(`${this.name} sold policy ${policy.policyId}`);
  }
}

export class Manager extends Employee {
  approveClaim(claim: Claim): void {
    if (claim.status !== "Assessed") {
      console.log("Claim must be assessed first.");
      return;
    }

    claim.status = "Approved";
    console.log(`Manager ${this.name} approved claim.`);
  }
}

export class ClaimsOfficer extends Employee {
  assessClaim(claim: Claim): void {
    if (claim.status !== "Submitted") {
      console.log("Claim cannot be assessed in its current state.");
      return;
    }

    claim.status = "Assessed";
    console.log(`Claims Officer ${this.name} assessed claim.`);
  }
}