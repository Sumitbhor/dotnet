using System.Diagnostics.CodeAnalysis;
using HR.Models;

namespace HR.Services;

public class HROperationsService
{
    public async Task<List<Employee>> GetEmployeesAsync()
    {
        
        await Task.Delay(20000);
        
        return new List<Employee>
        {
            new Employee { Id=101, Name="Amit", Department="IT", Salary=50000 },
            new Employee { Id=102, Name="Neha", Department="HR", Salary=40000 },
            new Employee { Id=103, Name="Ravi", Department="Finance", Salary=60000 }
        };

    }

    public async Task<double> CalculateBonusAsync(Employee emp)
    {
        await Task.Delay(1500);
        return emp.Salary;
    }

    public async Task SaveEmployeeAsync(Employee emp)
    {
        await Task.Delay(10000);
        Console.WriteLine($"Employee saved asynchronously: {emp.Name}");
    }
}