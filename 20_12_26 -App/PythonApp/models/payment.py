
# models/payment.py

class Payment:
    def __init__(self, payment_id, claim, amount):
        self.payment_id = payment_id
        self.claim = claim
        self.amount = amount
        self.status = "Pending"

    def process_payment(self):
        
        if self.claim.status != "Approved":
            print("Payment cannot be processed.")
            return False

        if self.amount > self.claim.amount:
            print("Payment exceeds approved claim amount.")
            return False

        self.status = "Completed"
        print(f"Payment of ₹{self.amount} completed.")
        return True

    def display(self):
        print("\n--- PAYMENT DETAILS ---")
        print(f"Payment ID: {self.payment_id}")
        print(f"Claim ID: {self.claim.claim_id}")
        print(f"Amount: ₹{self.amount}")
        print(f"Status: {self.status}")
