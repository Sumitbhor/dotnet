namespace manager ;
public class Employee
{
    public int id ;
    public string name ;
    public decimal salary ;

    public Employee()
    {
        this.id=1 ;
        this.name="Sumit";
        this.salary =50000;
    }

     public Employee(int id , string name , decimal salary)
    {
        this.id =id ;
        this.name =name ;
        this.salary =salary;
    }

    public void ShowInfo()
    {
        Console.WriteLine("id"+ id);
        Console.WriteLine("name :"+ name );
        Console.WriteLine("salary:"+ salary);
    }

}