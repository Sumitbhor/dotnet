export class Employee {
  constructor(employeeId, name) {
    this.employeeId = employeeId;
    this.name = name;
  }

  display() {
    console.log(`Employee ID: ${this.employeeId}`);
    console.log(`Name: ${this.name}`);
  }
}

export class Agent extends Employee {
  sellPolicy(customer, policy) {
    customer.purchasePolicy(policy);
    console.log(`${this.name} sold policy ${policy.policyId}`);
  }
}

export class Manager extends Employee {
  approveClaim(claim) {
    if (claim.status !== "Assessed") {
      console.log("Claim must be assessed first.");
      return;
    }

    claim.status = "Approved";
    console.log(`Manager ${this.name} approved claim.`);
  }
}

export class ClaimsOfficer extends Employee {
  assessClaim(claim) {
    if (claim.status !== "Submitted") {
      console.log("Claim cannot be assessed in its current state.");
      return;
    }

    claim.status = "Assessed";
    console.log(`Claims Officer ${this.name} assessed claim.`);
  }
}
