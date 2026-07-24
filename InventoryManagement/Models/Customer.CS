namespace InventoryManagement.Models;

public class Customer
{
    public int CustomerId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Address { get; set; }

    // Default Constructor
    public Customer() { }

    // Parameterized Constructor
    public Customer(
        int customerId,
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        string address)
    {
        CustomerId = customerId;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        Address = address;
    }

    // Display Method
    public void Display()
    {
        Console.WriteLine($"Customer Id   : {CustomerId}");
        Console.WriteLine($"First Name    : {FirstName}");
        Console.WriteLine($"Last Name     : {LastName}");
        Console.WriteLine($"Email         : {Email}");
        Console.WriteLine($"Phone Number  : {PhoneNumber}");
        Console.WriteLine($"Address       : {Address}");
    }

    // Override ToString()
    public override string ToString()
    {
        return $"CustomerId: {CustomerId}, " +
               $"FirstName: {FirstName}, " +
               $"LastName: {LastName}, " +
               $"Email: {Email}, " +
               $"PhoneNumber: {PhoneNumber}, " +
               $"Address: {Address}";
    }

    // Override Equals()
    public override bool Equals(object obj)
    {
        if (obj == null)
            return false;

        Customer other = obj as Customer;

        if (other == null)
            return false;

        return CustomerId == other.CustomerId;
    }

    // Override GetHashCode()
    public override int GetHashCode()
    {
        return HashCode.Combine(CustomerId);
    }
}