namespace Bank;

public class SavingsAccount : Account
{
    private  decimal MinimumBalance ;

    public SavingsAccount( int accountId, decimal balance, string customerName) : base(accountId, balance, customerName)
    {
        this.MinimumBalance = 500 ; 
    }

    public override void Pay(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Payment amount must be greater than 0.");

        if (Balance - amount < MinimumBalance)
            throw new InvalidOperationException(
                $"Payment failed. Minimum balance of {MinimumBalance} must be maintained.");

        Balance -= amount;
    }
}