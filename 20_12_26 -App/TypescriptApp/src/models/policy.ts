import { formatAmount } from "../utils/formatAmount.ts";

export abstract class Policy {

  status = "Active";
  readonly policyId: number;
  readonly customerId: number;
  protected readonly premium: number;
  readonly coverage: number;

  constructor(policyId: number,customerId: number,premium: number,coverage: number,) {
    this.policyId = policyId;
    this.customerId = customerId;
    this.premium = premium;
    this.coverage = coverage;
  }

  calculatePremium(): number {
    return this.premium;
  }

  display(): void {
    console.log(`Policy ID : ${this.policyId}`);
    console.log(`Customer  : ${this.customerId}`);
    console.log(`Premium   : ₹${formatAmount(this.premium)}`);
    console.log(`Coverage  : ₹${formatAmount(this.coverage)}`);
    console.log(`Status    : ${this.status}`);
  }
}

export class LifePolicy extends Policy {
  calculatePremium(): number {
    return this.premium * 1.1;
  }
}

export class HealthPolicy extends Policy {
  calculatePremium(): number {
    return this.premium * 1.15;
  }
}

export class MotorPolicy extends Policy {
  calculatePremium(): number {
    return this.premium * 1.05;
  }
}