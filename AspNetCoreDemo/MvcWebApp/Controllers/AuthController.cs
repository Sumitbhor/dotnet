using Microsoft.AspNetCore.Mvc;
using ECommercePortal.Models;
using MvcWebApp.Models;

namespace MvcWebApp.Controllers;

public class AuthController: Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        
        return View();
  }

    [HttpPost]

    public IActionResult Login (Customer credentials)
    {
        Customer? customer = CustomersController.customers.FirstOrDefault(c => c.Email == credentials.Email && c.Password == credentials.Password);

        if (customer != null)
        {
            return RedirectToAction("Index", "Home");
        }
        else
        {
            ViewData["Message"] = "Invalid email or password.";
            return View();
        }
    }

    [HttpGet]
    public IActionResult Register()
    { 
        return View();
    }
[HttpPost]
    public IActionResult Register(Customer customer )
    {
        if (customer.ConfirmPassword != customer.Password)
        {
            ViewData["Message"] = "Password and Confirm Password do not match.";
            return View();
        }
        else
        {
            CustomersController.customers.Add(customer);
            return  RedirectToAction("Login");
        }
        
    }

    public IActionResult ChangePassword()
    {
        return View();
    }
}