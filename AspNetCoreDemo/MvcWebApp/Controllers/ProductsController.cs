namespace MvcWebApp.Controllers;

using MvcWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

public class ProductController : Controller
{
    public static List<Product> products = new List<Product>
    {
        new Product{Id = 101, Name= "Laptop", Description= "HP Laptop", Price = 50000},
        new Product{Id = 102, Name= "Mobile", Description= "Samsung Mobile", Price = 20000},
        new Product{Id = 103, Name= "Tablet", Description= "Lenovo Tablet", Price = 15000},
        new Product{Id = 104, Name= "Smart Watch", Description= "Apple Smart Watch", Price = 30000},

    };

    public IActionResult List()
    {
        return View(products);
    }

    public IActionResult Details(int id)
    {
        Product? product = products.FirstOrDefault(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    [HttpGet]
    public IActionResult Insert()
    {
        return View();
    }

    [HttpPost]

    public IActionResult Insert(Product product)
    {
        products.Add(product);
        return RedirectToAction("List");
    }

    [HttpGet]
    public IActionResult Update(int id)
    {
        Product? product = products.FirstOrDefault(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    [HttpPost]
    public IActionResult Update(Product product)
    {
        Product? existingProduct = products.FirstOrDefault(p => p.Id == product.Id);
         if (existingProduct != null)
        {
            products.Remove(existingProduct);
        }
        products.Add(product);
        return RedirectToAction("List");
    
    }

    [HttpGet]
    public IActionResult Remove(int id)
    {
         Product? product = products.FirstOrDefault(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
        
    }
    [HttpPost]
    public IActionResult Remove(Product product)
    {
        Product? existingProduct =
            products.FirstOrDefault(p => p.Id == product.Id);

        if (existingProduct != null)
        {
            products.Remove(existingProduct);
        }

        return RedirectToAction("List");
    }
}