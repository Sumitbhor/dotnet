namespace Bank;

public abstract class Account
{
    public int AccountId { get; private set; }

    public string CustomerName { get; private set; }

    public decimal Balance { get; protected set; }

    protected Account(int accountId, decimal balance, string customerName)
    {
        AccountId = accountId;
        Balance = balance;
        CustomerName = customerName;
    }

    public abstract void Pay(decimal amount);

    public virtual void Credit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Credit amount must be greater than 0.");

        Balance += amount;
    }

    public virtual void Debit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Debit amount must be greater than 0.");

        if (amount > Balance)
            throw new InvalidOperationException("Insufficient balance.");

        Balance -= amount;
    }

    
}