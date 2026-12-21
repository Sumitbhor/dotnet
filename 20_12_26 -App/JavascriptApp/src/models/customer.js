import { Claim } from "./claim.js";

export class Customer {
  policies = [];
  claims = [];

  constructor(customerId, name, email) {
    this.customerId = customerId;
    this.name = name;
    this.email = email;
  }

  purchasePolicy(policy) {
    if (policy.customerId !== this.customerId) {
      throw new Error("Policy belongs to another customer.");
    }

    this.policies.push(policy);
    console.log(`${this.name} purchased policy ${policy.policyId}`);
  }

  submitClaim(policy, amount, reason) {
    if (!this.policies.includes(policy)) {
      throw new Error("Customer does not own this policy.");
    }

    if (policy.status !== "Active") {
      throw new Error("Policy is not active.");
    }

    if (!Number.isFinite(amount) || amount <= 0 || amount > policy.coverage) {
      throw new Error("Invalid claim amount.");
    }

    const claim = new Claim(this.claims.length + 1, this, policy, amount, reason);
    this.claims.push(claim);
    console.log(`Claim ${claim.claimId} submitted successfully.`);
    return claim;
  }

  display() {
    console.log(`Customer ID: ${this.customerId}`);
    console.log(`Name: ${this.name}`);
    console.log(`Email: ${this.email}`);
    console.log(`Policies: ${this.policies.length}`);
    console.log(`Claims: ${this.claims.length}`);
  }
}
