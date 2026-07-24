namespace InventoryManagement.Models;

public class Order
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public int EmployeeId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; }

    // Default Constructor
    public Order() { }

    // Parameterized Constructor
    public Order(
        int orderId,
        int customerId,
        int employeeId,
        DateTime orderDate,
        decimal totalAmount,
        string status)
    {
        OrderId = orderId;
        CustomerId = customerId;
        EmployeeId = employeeId;
        OrderDate = orderDate;
        TotalAmount = totalAmount;
        Status = status;
    }

    // Display Method
    public void Display()
    {
        Console.WriteLine($"Order Id      : {OrderId}");
        Console.WriteLine($"Customer Id   : {CustomerId}");
        Console.WriteLine($"Employee Id   : {EmployeeId}");
        Console.WriteLine($"Order Date    : {OrderDate}");
        Console.WriteLine($"Total Amount  : {TotalAmount}");
        Console.WriteLine($"Status        : {Status}");
    }

    // Override ToString()
    public override string ToString()
    {
        return $"OrderId: {OrderId}, " +
               $"CustomerId: {CustomerId}, " +
               $"EmployeeId: {EmployeeId}, " +
               $"OrderDate: {OrderDate}, " +
               $"TotalAmount: {TotalAmount}, " +
               $"Status: {Status}";
    }

    // Override Equals()
    public override bool Equals(object obj)
    {
        if (obj == null)
            return false;

        Order other = obj as Order;

        if (other == null)
            return false;

        return OrderId == other.OrderId;
    }

    // Override GetHashCode()
    public override int GetHashCode()
    {
        return HashCode.Combine(OrderId);
    }
}