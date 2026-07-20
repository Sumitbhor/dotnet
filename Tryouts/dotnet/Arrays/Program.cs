namespace Arrays;

class Product
{
    int id;
    string name;
    int quantity;
    decimal price;

    public Product(int id, string name, int quantity, decimal price)
    {
        this.id = id;
        this.name = name;
        this.quantity = quantity;
        this.price = price;
    }

    public void Display()
    {
        Console.WriteLine($"Id: {id}, Name: {name}, Quantity: {quantity}, Price: {price}");
    }
}


class Program
{
    public static void Main(string[] args)
    {
        Product[] products = new Product[5]
        {
            new Product(101, "Mouse", 10, 500),
            new Product(102, "Keyboard", 20, 800),
            new Product(103, "Monitor", 5, 7000),
            new Product(104, "Laptop", 3, 55000),
            new Product(105, "Pen Drive", 50, 700)
        };


        foreach(Product product in products)
        {
            product.Display();
        }
    }
}