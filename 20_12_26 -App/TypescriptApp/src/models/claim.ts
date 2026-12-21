import type { Customer } from "./customer.ts";
import type { Policy } from "./policy.ts";
import { formatAmount } from "../utils/formatAmount.ts";

export type ClaimStatus = "Submitted" | "Assessed" | "Approved";

export class Claim {
  
  status: ClaimStatus = "Submitted";
  readonly claimId: number;
  readonly customer: Customer;
  readonly policy: Policy;
  readonly amount: number;
  readonly reason: string;

  constructor(claimId: number,customer: Customer, policy: Policy, amount: number, reason: string,) {
    this.claimId = claimId;
    this.customer = customer;
    this.policy = policy;
    this.amount = amount;
    this.reason = reason;
  }

  display(): void {
    console.log("\n--- CLAIM DETAILS ---");
    console.log(`Claim ID: ${this.claimId}`);
    console.log(`Customer: ${this.customer.name}`);
    console.log(`Policy: ${this.policy.policyId}`);
    console.log(`Amount: ₹${formatAmount(this.amount)}`);
    console.log(`Reason: ${this.reason}`);
    console.log(`Status: ${this.status}`);
  }
}
