namespace EventHandling;

public delegate void AccountOperation(); // Step 1: Declare a delegate

public class Account
{
    private int balance;
    
    // Step 2: Declare events
    public event AccountOperation UnderBalance;
    public event AccountOperation OverBalance;

    public Account(int amount) { balance = amount; }

    public void Deposit(int amount)
    {
        balance += amount;
        if (balance > 100000)
            OverBalance(); // Step 3: Raise the event
    }

    public void Withdraw(int amount)
    {
        balance -= amount;
        if (balance < 5000)
            UnderBalance(); // Raise another event
    }
}