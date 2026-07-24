namespace HR;
class Employee
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Position { get; set; }
    public int salary { get; set; }
    
    public Employee(string name, int age, string position, int Salary)
    {
        Name = name;
        Age = age;
        Position = position;
        salary = Salary;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}, Position: {Position}, Salary: {salary}");
    }


}