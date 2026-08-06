using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticAssets;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using MvcWebApp.Models;
namespace MvcWebApp.Controllers;

public class CartController : Controller
{
    private static List<CartItem> cart = new List<CartItem>();

    public IActionResult Index()
    {
        return View(cart);
    }

    [HttpGet]
    public IActionResult AddToCart(int id)
    {
        Product product = new Product();
        return View(product);
    }

    [HttpPost]

    public IActionResult AddToCart(int id, int qunatity)
    {
        CartItem item = cart.FirstOrDefault(cart => cart.Product.Id == id);
        if (item == null)
        {
            Product product = new Product();
            cart.Add(new CartItem()
            {
                Product = product,
                Qunatity = qunatity
            });
        }
        else
        {
            item.Qunatity += qunatity;
        }

        return RedirectToAction("Index");

    }
    public IActionResult Remove(int id)
    {
        CartItem item = cart.FirstOrDefault(c => c.Product.Id == id);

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


        public IActionResult Checkout()
        {
            ViewBag.TotalAmount = cart.Sum(c => c.Product.Price * c.Qunatity);

            return View();
        }   
}
