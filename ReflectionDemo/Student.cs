namespace ReflectionDemo;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Student()
    {
        Id = 1;
        Name = "Sumit";
    }

    public void Display()
    {
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"Name: {Name}");
    }

    public void Study()
    {
        Console.WriteLine("Student is studying.");
    }
}