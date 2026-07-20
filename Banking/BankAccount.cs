namespace Banking;

public class BankAccount : IBankAccount
{
    private int AccountNumber;
    string name;

    private decimal balance;
    public BankAccount(int AccountNumber, decimal balance, string name)
    {
        this.AccountNumber = AccountNumber;
        this.balance = balance;
        this.name = name;

    }
    public void Credit(decimal Amount)
    {
        balance += Amount;
        Console.WriteLine("Amount" + Amount + "credited successfully");
    }

    public void Debit(decimal amount)
    {
        if (amount <= balance)
        {
            balance -= amount;
            Console.WriteLine($"₹{amount} debited successfully.");
        }
        else
        {
            Console.WriteLine("Insufficient Balance.");
        }
    }
   public void displayinfo()
    {
        Console.WriteLine("Name:"+ this.name);
        Console.WriteLine("Account Number:"+ this.AccountNumber);
        Console.WriteLine("balance"+ this.balance);

    }

}