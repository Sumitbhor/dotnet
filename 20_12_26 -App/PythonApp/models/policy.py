class Policy:
    def __init__(self, policy_id, customer_id, premium, coverage):
        self.policy_id=policy_id
        self.customer_id = customer_id
        self.premium = premium
        self.coverage = coverage
        self.status = "Active"

    def calculate_premium(self):
        return self.premium

    def display(self):
        print(f"Policy ID : {self.policy_id}")
        print(f"Customer  : {self.customer_id}")
        print(f"Premium   : ₹{self.premium}")
        print(f"Coverage  : ₹{self.coverage}")
        print(f"Status    : {self.status}")


# method overriding

class LifePolicy(Policy):
    def __init__(self, policy_id, customer_id, premium, coverage):
        super().__init__(policy_id, customer_id, premium, coverage)

    def calculate_premium(self):
        return self.premium * 1.10


class HealthPolicy(Policy):
    def __init__(self, policy_id, customer_id, premium, coverage):
        super().__init__(policy_id, customer_id, premium, coverage)

    def calculate_premium(self):
        return self.premium * 1.15


class MotorPolicy(Policy):
    def __init__(self, policy_id, customer_id, premium, coverage):
        super().__init__(policy_id, customer_id, premium, coverage)

    def calculate_premium(self):
        return self.premium * 1.05

