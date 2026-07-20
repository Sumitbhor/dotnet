namespace Banking;
public class Banking
{
    public static void Main(string []args)
    {
        IBankAccount bankAccount = new BankAccount(1, 1234, "John");
        bankAccount.Credit(500);
        bankAccount.Debit(200);
        bankAccount.displayinfo();

    }
}