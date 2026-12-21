import type { Claim } from "./claim.ts";
import { formatAmount } from "../utils/formatAmount.ts";

export class Payment {

  status = "Pending";
  readonly paymentId: number;
  readonly claim: Claim;
  readonly amount: number;

  constructor(paymentId: number, claim: Claim, amount: number) {
    this.paymentId = paymentId;
    this.claim = claim;
    this.amount = amount;
  }

  processPayment(): boolean {
    if (this.claim.status !== "Approved") {
      console.log("Payment cannot be processed.");
      return false;
    }

    if (this.amount > this.claim.amount) {
      console.log("Payment exceeds approved claim amount.");
      return false;
    }

    this.status = "Completed";
    console.log(`Payment of ₹${formatAmount(this.amount)} completed.`);
    return true;
  }

  display(): void {
    console.log("\n--- PAYMENT DETAILS ---");
    console.log(`Payment ID: ${this.paymentId}`);
    console.log(`Claim ID: ${this.claim.claimId}`);
    console.log(`Amount: ₹${formatAmount(this.amount)}`);
    console.log(`Status: ${this.status}`);
  }
}