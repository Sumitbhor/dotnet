namespace MvcWebApp.Models;

public enum UserType
{
   Customer,
   ShopKeeper
}
public class User
{
   public int Id { get; set; }
   public string? Name { get; set; }

   public UserType UserType { get; set; }
   public string? Email { get; set; }
   public string? Phone { get; set; }
   public string? Password { get; set; }
   public string? ConfirmPassword { get; set; }

   public string? State { get; set; }
   public decimal Salary { get; set; }
}