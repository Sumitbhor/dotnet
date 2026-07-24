using Departments;
using Managers;
using Services ;

namespace Insurance;
public class Program
{
    public static void Main(string[] args)
    {
        PolicyManager policyManager = new PolicyManager();
        SalesDepartments salesDepartments = new SalesDepartments();
        NotificationService notificationService = new NotificationService();

        policyManager.OnPolicyPurchased +=salesDepartments.OnPolicyPurchased;
        policyManager.OnPolicyPurchased+= notificationService.WelComeCustomer;
        
        UIManager uIManager=new UIManager(policyManager);
        uIManager.DisplayMenu();
    }
}