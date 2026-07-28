namespace Catalog;

using System.Collections.Generic;
using Entities;

public class ProdutService
{
    static List<Product> products = new List<Product>()
    {
        new Product(1, "sumit ", 50000)
    };

    public static List<Product> GetAll()
    {
        return products;
        // Thread.Sleep(30000);
    }

    public static string InsertProduct(Product product)
    {
        products.Add(product);
        return "product add sucessfully";
    }


    public static string 
    updateProduct(Product product1)
    {

        foreach (Product product in products)
        {
            if (product.Id == product1.Id)
            {
                product.Title = product1.Title;
                product.Price = product1.Price;
            }
            
        }
        return "product updated succefully ";
    }

    public static string deleteProduct(int id)
    {
        foreach (Product product in products)
        {
            if (product.Id == id)
            {
                products.Remove(product);
            }
            
        }
        return "product deleted succefully ";
    }
}


