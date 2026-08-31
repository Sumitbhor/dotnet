namespace Bank ;
public class Program
{
    public static void Main(string [] args)
    {
        Account sa1 = new SavingsAccount(1000, 50000, "shivam");
        Console.WriteLine (sa1.Balance);
        sa1.Credit(5000);
        sa1.Pay(500);

        Console.WriteLine (sa1.Balance);
    }
}