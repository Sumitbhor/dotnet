namespace InventoryManagement.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public int QuantityInStock { get; set; }
    public int SupplierId { get; set; }

    public Product() { }
    public Product(int id, string name, string category, string description, decimal price, int quantityInStock, int supplierId)
    {
        this.Id = id;
        this.Name = name;
        this.Category = category;
        this.Description = description;
        this.Price = price;
        this.QuantityInStock = quantityInStock;
        this.SupplierId = supplierId;
    }
    public void Display()
    {
        Console.WriteLine("Id: " + Id);
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Category: " + Category);
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine("Price: " + Price);
        Console.WriteLine("Quantity In Stock : " + QuantityInStock);
        Console.WriteLine("Supplier id: " + SupplierId);
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0)
        {
            Console.WriteLine("Invalid quantity.");
            return;
        }

        QuantityInStock += quantity;
    }

    public void RemoveStock(int quantity)
    {
        if (quantity <= 0)
        {
            Console.WriteLine("Invalid quantity.");
            return;
        }

        if (quantity > QuantityInStock)
        {
            Console.WriteLine("Insufficient stock.");
            return;
        }

        QuantityInStock -= quantity;
    }

    public override string ToString()
    {
        return $"Id: {Id}, Name: {Name}, Category: {Category}, Description: {Description}, Price: {Price}, Quantity In Stock: {QuantityInStock}, Supplier Id: {SupplierId}";
    }

     public override bool Equals(object obj)
    {
        if(obj == null)
            return false;


        Product other = obj as Product;


        if(other == null)
            return false;


        return this.Id == other.Id;
    }

   public override int GetHashCode()
{
    return HashCode.Combine(Id);
}
}