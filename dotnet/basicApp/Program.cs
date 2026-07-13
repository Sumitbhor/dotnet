using System.Globalization;

namespace Calculator ;
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter your number 1:");
        double num1 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter your number 2:");
        double num2 = Convert.ToDouble(Console.ReadLine());
        Calculator calculator = new Calculator(num1, num2);

        double result = calculator.Add();
        Console.WriteLine("result : "+ result);


    }
}