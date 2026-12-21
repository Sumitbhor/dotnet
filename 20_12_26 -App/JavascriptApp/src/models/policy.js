import { formatAmount } from "../utils/formatAmount.js";

export class Policy {
  status = "Active";

  constructor(policyId, customerId, premium, coverage) {
    if (new.target === Policy) {
      throw new TypeError("Policy is an abstract base class.");
    }

    this.policyId = policyId;
    this.customerId = customerId;
    this.premium = premium;
    this.coverage = coverage;
  }

  calculatePremium() {
    return this.premium;
  }

  display() {
    console.log(`Policy ID : ${this.policyId}`);
    console.log(`Customer  : ${this.customerId}`);
    console.log(`Premium   : ₹${formatAmount(this.premium)}`);
    console.log(`Coverage  : ₹${formatAmount(this.coverage)}`);
    console.log(`Status    : ${this.status}`);
  }
}

export class LifePolicy extends Policy {
  calculatePremium() {
    return this.premium * 1.1;
  }
}

export class HealthPolicy extends Policy {
  calculatePremium() {
    return this.premium * 1.15;
  }
}

export class MotorPolicy extends Policy {
  calculatePremium() {
    return this.premium * 1.05;
  }
}
