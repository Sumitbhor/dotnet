using HR ;
using fileManager ;
class Program
{
    public static void Main(string[] args)
    {
        
        string filename="Employee.json";

        // List<Employee> employees = new List<Employee>
        // {
        //     new Employee("John", 30, "Manager", 50000),
        //     new Employee("Jane", 25, "Developer", 40000),
        //     new Employee("Bob", 35, "Designer", 45000)

        // };
        // FileManager.serialize(employees, filename);
        List<Employee> emps = FileManager.deserialize(filename);

        foreach (Employee emp in emps)
        {
            emp.DisplayInfo();
        }
    }
}