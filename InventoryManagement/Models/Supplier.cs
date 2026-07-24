namespace InventoryManagement.Models;

public class Supplier
{
    public int SupplierId { get; set; }
    public string CompanyName { get; set; }
    public string ContactPerson { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Address { get; set; }

    // Default Constructor
    public Supplier() { }

    // Parameterized Constructor
    public Supplier(
        int supplierId,
        string companyName,
        string contactPerson,
        string email,
        string phoneNumber,
        string address)
    {
        SupplierId = supplierId;
        CompanyName = companyName;
        ContactPerson = contactPerson;
        Email = email;
        PhoneNumber = phoneNumber;
        Address = address;
    }

    // Display Method
    public void Display()
    {
        Console.WriteLine($"Supplier Id   : {SupplierId}");
        Console.WriteLine($"Company Name : {CompanyName}");
        Console.WriteLine($"Contact Person : {ContactPerson}");
        Console.WriteLine($"Email : {Email}");
        Console.WriteLine($"Phone Number : {PhoneNumber}");
        Console.WriteLine($"Address : {Address}");
    }

    // Override ToString()
    public override string ToString()
    {
        return $"SupplierId: {SupplierId}, " +
               $"CompanyName: {CompanyName}, " +
               $"ContactPerson: {ContactPerson}, " +
               $"Email: {Email}, " +
               $"PhoneNumber: {PhoneNumber}, " +
               $"Address: {Address}";
    }

    // Override Equals()
    public override bool Equals(object obj)
    {
        if (obj == null)
            return false;

        Supplier other = obj as Supplier;

        if (other == null)
            return false;

        return SupplierId == other.SupplierId;
    }

    // Override GetHashCode()
    public override int GetHashCode()
    {
        return HashCode.Combine(SupplierId);
    }
}