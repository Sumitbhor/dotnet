
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TestMyhotelApp.Models;

namespace TestMyhotelApp.Controllers;

public class DishesController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
       public IActionResult Details()
    {
        return View();
    }
}