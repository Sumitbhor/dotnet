
# services/insurance_service.py

from models.payment import Payment

class InsuranceService:

    def __init__(self):
        self.payments = []

    def process_claim(self, claims_officer, manager, claim):
        # Step 1: Assessment
        claims_officer.assess_claim(claim)

        # Step 2: Approval
        manager.approve_claim(claim)

        # Step 3: Payment
        if claim.status == "Approved":
            payment = Payment(len(self.payments) + 1,claim, claim.amount)

            if payment.process_payment():
                self.payments.append(payment)
                return payment
        return None
