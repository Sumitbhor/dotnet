using  EmployeeManagementSystem;
namespace SimpleApp
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Employee emp1 = new Employee(1, "sanika", 5000);

            emp1.Display();
            double TotalSalary= emp1.ComputePay(1);
            Console.WriteLine(TotalSalary);
        }
    }
}