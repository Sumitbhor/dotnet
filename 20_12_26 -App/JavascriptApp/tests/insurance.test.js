import assert from "node:assert/strict";
import test from "node:test";
import { Customer } from "../src/models/customer.js";
import { ClaimsOfficer, Manager } from "../src/models/employee.js";
import { Payment } from "../src/models/payment.js";
import { HealthPolicy, LifePolicy } from "../src/models/policy.js";
import { InsuranceService } from "../src/services/insuranceService.js";

test("processes a claim through assessment, approval, and payment", () => {
  const customer = new Customer(1, "Rahul", "rahul@example.com");
  const policy = new LifePolicy(101, 1, 10000, 100000);
  customer.purchasePolicy(policy);

  const claim = customer.submitClaim(policy, 78000, "Covered event");
  const service = new InsuranceService();
  const payment = service.processClaim(
    new ClaimsOfficer(2, "Sneha"),
    new Manager(3, "Priya"),
    claim,
  );

  assert.equal(claim.status, "Approved");
  assert.equal(payment?.amount, 78000);
  assert.equal(payment?.status, "Completed");
  assert.deepEqual(service.payments, [payment]);
});

test("rejects claims for unowned, inactive, or invalid claim amounts", () => {
  const customer = new Customer(1, "Rahul", "rahul@example.com");
  const policy = new HealthPolicy(101, 1, 5000, 50000);
  const otherPolicy = new LifePolicy(102, 2, 10000, 100000);
  customer.purchasePolicy(policy);

  assert.throws(() => customer.submitClaim(otherPolicy, 100, "Not owned"), /does not own/);
  assert.throws(() => customer.submitClaim(policy, 0, "Zero"), /Invalid claim amount/);
  assert.throws(
    () => customer.submitClaim(policy, 50001, "Over coverage"),
    /Invalid claim amount/,
  );
  policy.status = "Inactive";
  assert.throws(() => customer.submitClaim(policy, 100, "Inactive"), /not active/);
});

test("requires assessment before approval and payment", () => {
  const customer = new Customer(1, "Rahul", "rahul@example.com");
  const policy = new LifePolicy(101, 1, 10000, 100000);
  customer.purchasePolicy(policy);
  const claim = customer.submitClaim(policy, 1000, "Covered event");

  const manager = new Manager(3, "Priya");
  const officer = new ClaimsOfficer(2, "Sneha");
  const payment = new Payment(1, claim, claim.amount);

  manager.approveClaim(claim);
  assert.equal(claim.status, "Submitted");
  assert.equal(payment.processPayment(), false);
  officer.assessClaim(claim);
  manager.approveClaim(claim);
  assert.equal(payment.processPayment(), true);

  assert.equal(claim.status, "Approved");
  assert.equal(payment.status, "Completed");
});

test("applies policy-specific premium rates", () => {
  assert.equal(new LifePolicy(1, 1, 10000, 100000).calculatePremium(), 11000);
  assert.equal(new HealthPolicy(2, 1, 5000, 100000).calculatePremium(), 5750);
});
