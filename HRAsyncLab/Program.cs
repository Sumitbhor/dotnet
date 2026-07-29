using System.Runtime.InteropServices;
using HR.Models;
using HR.Services;
class program
{
    static async Task Main()
    {
        Console.WriteLine("Hr system Started....\n");

        HROperationsService service = new HROperationsService();

    

        var employees = await service.GetEmployeesAsync();

    

        Console.WriteLine("Employee loaded");

        employees.ForEach(e => Console.WriteLine(e));


        Console.WriteLine("\nCalculating bonus asynchronously...");

    

        double bonus = await service.CalculateBonusAsync(employees[0]);

    

        Console.WriteLine($"Bonus for {employees[0].Name}:{bonus}");
        

        await service.SaveEmployeeAsync(employees[0]);

        Console.WriteLine("\nHR System Completed.");

    }
}