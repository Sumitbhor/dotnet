import { formatAmount } from "../utils/formatAmount.js";

export class Claim {
  status = "Submitted";

  constructor(claimId, customer, policy, amount, reason) {
    this.claimId = claimId;
    this.customer = customer;
    this.policy = policy;
    this.amount = amount;
    this.reason = reason;
  }

  display() {
    console.log("\n--- CLAIM DETAILS ---");
    console.log(`Claim ID: ${this.claimId}`);
    console.log(`Customer: ${this.customer.name}`);
    console.log(`Policy: ${this.policy.policyId}`);
    console.log(`Amount: ₹${formatAmount(this.amount)}`);
    console.log(`Reason: ${this.reason}`);
    console.log(`Status: ${this.status}`);
  }
}
