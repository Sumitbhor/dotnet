class Employee:

    def __init__(self, employee_id, name):
        self.employee_id = employee_id
        self.name = name

    def display(self):
        print(f"Employee ID: {self.employee_id}")
        print(f"Name: {self.name}")


class Agent(Employee):
    def sell_policy(self, customer, policy):
        customer.purchase_policy(policy)
        print(f"{self.name} sold policy {policy.policy_id}")


class Manager(Employee):
    def approve_claim(self, claim):
        if claim.status == "Assessed":
            claim.status = "Approved"
            print(f"Manager {self.name} approved claim.")
        else:
            print("Claim must be assessed first.")


class ClaimsOfficer(Employee):
    def assess_claim(self, claim):
        if claim.status == "Submitted":
            claim.status = "Assessed"
            print(f"Claims Officer {self.name} assessed claim.")
        else:
            print("Claim cannot be assessed in its current state.")