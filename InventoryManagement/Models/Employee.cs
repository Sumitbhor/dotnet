namespace InventoryManagement.Models;

public class Employee
{
    public int EmployeeId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Designation { get; set; }
    public decimal Salary { get; set; }

    // Default Constructor
    public Employee() { }

    // Parameterized Constructor
    public Employee(
        int employeeId,
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        string designation,
        decimal salary)
    {
        EmployeeId = employeeId;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        Designation = designation;
        Salary = salary;
    }

    // Display Method
    public void Display()
    {
        Console.WriteLine($"Employee Id  : {EmployeeId}");
        Console.WriteLine($"First Name   : {FirstName}");
        Console.WriteLine($"Last Name    : {LastName}");
        Console.WriteLine($"Email        : {Email}");
        Console.WriteLine($"Phone Number : {PhoneNumber}");
        Console.WriteLine($"Designation  : {Designation}");
        Console.WriteLine($"Salary       : {Salary}");
    }

    // Override ToString()
    public override string ToString()
    {
        return $"EmployeeId: {EmployeeId}, " +
               $"FirstName: {FirstName}, " +
               $"LastName: {LastName}, " +
               $"Email: {Email}, " +
               $"PhoneNumber: {PhoneNumber}, " +
               $"Designation: {Designation}, " +
               $"Salary: {Salary}";
    }

    // Override Equals()
    public override bool Equals(object obj)
    {
        if (obj == null)
            return false;

        Employee other = obj as Employee;

        if (other == null)
            return false;

        return EmployeeId == other.EmployeeId;
    }

    // Override GetHashCode()
    public override int GetHashCode()
    {
        return HashCode.Combine(EmployeeId);
    }
}