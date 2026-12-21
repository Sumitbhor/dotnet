import type { Claim } from "../models/claim.ts";
import type { ClaimsOfficer, Manager } from "../models/employee.ts";
import { Payment } from "../models/payment.ts";

export class InsuranceService {
  
  readonly payments: Payment[] = [];

  processClaim(claimsOfficer: ClaimsOfficer, manager: Manager, claim: Claim): Payment | null {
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