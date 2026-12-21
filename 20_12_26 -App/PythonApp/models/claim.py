
# models/claim.py

class Claim:
    
    def __init__(self, claim_id, customer, policy, amount, reason):
        self.claim_id = claim_id
        self.customer = customer
        self.policy = policy
        self.amount = amount
        self.reason = reason
        self.status = "Submitted"

    def display(self):
        print("\n--- CLAIM DETAILS ---")
        print(f"Claim ID: {self.claim_id}")
        print(f"Customer: {self.customer.name}")
        print(f"Policy: {self.policy.policy_id}")
        print(f"Amount: ₹{self.amount}")
        print(f"Reason: {self.reason}")
        print(f"Status: {self.status}")
