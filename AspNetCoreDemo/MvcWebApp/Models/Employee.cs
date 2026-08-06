namespace MvcWebApp.Models;
public class Employee
{
   public int Id { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Password { get; set; }
    public string? ConfirmPassword { get; set; }

    public string? State { get; set; }
     public decimal Salary { get ; set ;}
}