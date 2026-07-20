namespace Banking ;
public interface IBankAccount
{
     void Credit(decimal Amount);
     void Debit (decimal Amount);

     void displayinfo();
}