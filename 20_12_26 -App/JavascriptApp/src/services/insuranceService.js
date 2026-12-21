import { Payment } from "../models/payment.js";

export class InsuranceService {
  payments = [];

  processClaim(claimsOfficer, manager, claim) {
    claimsOfficer.assessClaim(claim);
    manager.approveClaim(claim);

    if (claim.status !== "Approved") {
      return null;
    }

    const payment = new Payment(this.payments.length + 1, claim, claim.amount);
    if (!payment.processPayment()) {
      return null;
    }

    this.payments.push(payment);
    return payment;
  }
}
