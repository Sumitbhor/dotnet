using Microsoft.AspNetCore.Mvc;
using ECommercePortal.Models;
using MvcWebApp.Models;

namespace ECommercePortal.Controllers;

public class AuthController: Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        Credentials credentials = new Credentials();
        credentials.UserName = "Summit ";
        credentials.Password = "Sumit1@2";

        return View(credentials);
  
    }

    [HttpPost]

    public IActionResult Login (Credentials credentials)
    {
        if(credentials.UserName== "Sumit"&& credentials.Password == "Sumit1@2")
        {
            return RedirectToAction("WelCome", "Home");
        }
        else
        {
            ViewData["Message"]= "Invalid User Name or Password";
            return View();
        }
    }

    [HttpGet]
    public IActionResult Register()
    {
        Employee customer = new Employee();
        return View(customer);
    }
[HttpPost]
    public IActionResult Register(Employee employee)
    {

        Console.WriteLine(employee.Name);
        Console.WriteLine(employee.Email);
        Console.WriteLine(employee.Phone);
        Console.WriteLine(employee.State);
        Console.WriteLine(employee.Password);


        return  RedirectToAction("Login");
    }

    public IActionResult ChangePassword()
    {
        return View();
    }
}