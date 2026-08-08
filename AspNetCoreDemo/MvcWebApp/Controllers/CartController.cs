using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticAssets;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using MvcWebApp.Models;
namespace MvcWebApp.Controllers;

public class CartController : Controller
{
    public  static List<CartItem> cart = new List<CartItem>();

    public IActionResult Index()
    {
        return View(cart);
    }

    [HttpGet]
    public IActionResult AddToCart(int id)
    {
        Product product = ProductController.products.FirstOrDefault(p => p.Id == id);
       
        
        return View(product);
    }
    
    [HttpPost]

    public IActionResult AddToCart(int id, int quantity)
    {
         Product product = ProductController.products.FirstOrDefault(p => p.Id == id);
       
         if(product == null)
        {
            return NotFound();
        }
        else
        {
            CartItem? item = cart.FirstOrDefault(c => c.Product.Id == id);
            if (item != null)
            {
                item.Quantity+= quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    Product = product,
                    Quantity = quantity
                });
            }
        }

        return RedirectToAction("Index", "Home");

    }
    public IActionResult Remove(int id)
    {
        CartItem? item = cart.FirstOrDefault(c => c.Product.Id == id);

        if (item != null)
        {
            cart.Remove(item);
        }

        return RedirectToAction("Index");
    }

    public IActionResult Clear()
    {
        cart.Clear();
        return RedirectToAction("Index");
    }


        // public IActionResult Checkout()
        // {
        //     ViewBag.TotalAmount = cart.Sum(c => c.Product.Price * c.Quantity);

        //     return View();
        // }   
}
