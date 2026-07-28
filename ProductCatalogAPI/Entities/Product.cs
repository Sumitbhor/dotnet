namespace Entities;

public class Product
{
    public int Id{get;set;}
    public string Title{get;set;}
    public double Price{get;set;}

    Product()
    {
        
    }
    public Product(int id , string title,double price)
    {
        this.Id= id;
        this.Title=title;
        this.Price=price;

    }
}