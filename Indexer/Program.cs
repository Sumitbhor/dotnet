namespace Entity ;
class Program
{
    public static void Main(string [] args)
    {
        StudentCollection students = new StudentCollection();
        Console.WriteLine(students[0]);

        students[3]=new Student{Id= 65 , Name="hari"};
        Console.WriteLine(students[3]);
    }
}