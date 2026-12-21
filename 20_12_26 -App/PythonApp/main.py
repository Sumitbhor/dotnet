from models.customer import Customer
from models.policy import LifePolicy, HealthPolicy, MotorPolicy
from models.employee import Agent, Manager, ClaimsOfficer
from services.insurance_service import InsuranceService

#Transflower Insurance Claim Processing Application

# Steps
# 1. Create Customer
# 2. Create Employees
# 3. Create Insurance Policies
# 4. Agent sells policies
# 5. Demonstrate Polymorphism
# 6. Customer submits a claim
# 7. Process claim
# 8. Display final details

# 1. Create Customer

print("Welcome to Transflower Insurance Corporation")

customer = Customer(101,"Rahul","rahul@gmail.com")


# 2. Create Employees
agent = Agent(201, "Amit")
manager = Manager(202, "Priya")
officer = ClaimsOfficer(203, "Sneha")


# 3. Create Insurance Policies
life = LifePolicy(1001, 101, 10000, 1000000)
health = HealthPolicy(1002, 101, 5000, 500000)
motor = MotorPolicy(1003, 101, 3000, 200000)

# 4. Agent sells policies
agent.sell_policy(customer, life)
agent.sell_policy(customer, health)
agent.sell_policy(customer, motor)

# 5. Demonstrate Polymorphism

print("\n--- PREMIUM CALCULATION ---")

policies = [life, health, motor]
for policy in policies:
    print( f"Policy {policy.policy_id}: " f"₹{policy.calculate_premium():,.2f}" )


# 6. Customer submits a claim
claim = customer.submit_claim(life,78000, "Medical and family emergency")


# 7. Process claim
service = InsuranceService()

payment = service.process_claim(officer,manager, claim)

# 8. Display final details
customer.display()
claim.display()

if payment:
    payment.display()