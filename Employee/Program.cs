using System.Net.Http.Headers;
using manager ;
public class Program
{
    public static void Main(string[] args)
    {
        Employee emp1 = new Employee();
        Employee emp2 = new Employee(5, "Aditya", 600000);
     

        emp1.ShowInfo();
        emp2.ShowInfo();

       
    }
}




