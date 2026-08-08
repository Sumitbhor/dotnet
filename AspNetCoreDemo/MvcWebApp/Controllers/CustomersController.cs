using Microsoft.AspNetCore.Mvc;
using MvcWebApp.Models;

namespace MvcWebApp.Controllers;
public class CustomersController:Controller
{
    public static List<Customer> customers = new List<Customer>()
    {
        new Customer { Id = 1, Name = "John Doe", Email = "john.doe@example.com", Phone = "123-456-7890", Password = "password123", ConfirmPassword = "password123", State = "California", Salary = 50000.00m },
        new Customer { Id = 2, Name = "Jane Smith", Email = "jane.smith@example.com", Phone = "098-765-4321", Password = "password456", ConfirmPassword = "password456", State = "New York", Salary = 60000.00m },
        new Customer { Id = 3, Name = "Alice Johnson", Email = "alice.johnson@example.com", Phone = "555-555-5555", Password = "password789", ConfirmPassword = "password789", State = "Texas", Salary = 55000.00m }
    };
    public IActionResult CustomersList()
    {
        return View(customers);
    }
}
