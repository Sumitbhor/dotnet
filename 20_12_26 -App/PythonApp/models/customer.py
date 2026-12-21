
# models/customer.py

class Customer:
    def __init__(self, customer_id, name, email):
        self.customer_id = customer_id
        self.name = name
        self.email = email
        self.policies = []
        self.claims = []

    def purchase_policy(self, policy):
        if policy.customer_id != self.customer_id:
            raise ValueError("Policy belongs to another customer.")

        self.policies.append(policy)
        print(f"{self.name} purchased policy {policy.policy_id}")
      
    def submit_claim(self, policy, amount, reason):

        if policy not in self.policies:
            raise ValueError("Customer does not own this policy.")

        if policy.status != "Active":
            raise ValueError("Policy is not active.")

        if amount <= 0 or amount > policy.coverage:
            raise ValueError("Invalid claim amount.")

        from models.claim import Claim

        claim = Claim(len(self.claims) + 1,self, policy, amount, reason)

        self.claims.append(claim)
        print(f"Claim {claim.claim_id} submitted successfully.")

        return claim

    def display(self):
        print(f"Customer ID: {self.customer_id}")
        print(f"Name: {self.name}")
        print(f"Email: {self.email}")
        print(f"Policies: {len(self.policies)}")
        print(f"Claims: {len(self.claims)}")
