import { formatAmount } from "../utils/formatAmount.js";

export class Payment {
  status = "Pending";

  constructor(paymentId, claim, amount) {
    this.paymentId = paymentId;
    this.claim = claim;
    this.amount = amount;
  }

  processPayment() {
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

  display() {
    console.log("\n--- PAYMENT DETAILS ---");
    console.log(`Payment ID: ${this.paymentId}`);
    console.log(`Claim ID: ${this.claim.claimId}`);
    console.log(`Amount: ₹${formatAmount(this.amount)}`);
    console.log(`Status: ${this.status}`);
  }
}
