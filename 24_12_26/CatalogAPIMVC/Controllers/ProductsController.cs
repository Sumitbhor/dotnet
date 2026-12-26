using Microsoft.AspNetCore.Mvc;
using CatalogAPIMVC.Models;

namespace CatalogAPIMVC.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController: ControllerBase
{

    //Action Method

    [HttpGet]
    public IActionResult GetAll()
    {
        List<Product> products = new List<Product>()
        {
            new Product { Id = 1, Name = "Laptop", Price = 55000 },
            new Product { Id = 2, Name = "Mobile", Price = 25000 },
            new Product { Id = 3, Name = "Keyboard", Price = 1500 },
            new Product { Id = 4, Name = "Mouse", Price = 500 },
            new Product { Id = 5, Name = "Monitor", Price = 12000 }
        };
        return Ok(products);
    }

    [HttpPost]
    public IActionResult Insert(Product product)
    {
        Console.WriteLine("Product inserted");
        return Ok();
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id,Product producttoUpdate)
    {

        Console.WriteLine("Product updated");
        return Ok();
    }

    [HttpDelete("{id}")]
    public IActionResult Remove(int id)
    {

        Console.WriteLine("Product removed");
        return Ok();
    }

}