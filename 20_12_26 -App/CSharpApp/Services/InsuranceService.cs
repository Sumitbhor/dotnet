using CSApp.Models;

namespace CSApp.Services;

public sealed class InsuranceService
{
    public List<Payment> Payments { get; } = [];

    public Payment? ProcessClaim(ClaimsOfficer claimsOfficer, Manager manager, Claim claim)
    {
        claimsOfficer.AssessClaim(claim);
        manager.ApproveClaim(claim);

        if (claim.Status != "Approved")
        {
            return null;
        }

        var payment = new Payment(Payments.Count + 1, claim, claim.Amount);
        if (!payment.ProcessPayment())
        {
            return null;
        }

        Payments.Add(payment);
        return payment;
    }
}
