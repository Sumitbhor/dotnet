using System.Reflection;

namespace ReflectionDemo;

class Program
{
    static void Main()
    {
        // 1. Get currently executing assembly
        Assembly assembly = Assembly.LoadFile(@"D:\Github\dotnet\ReflectionDemo\bin\Debug\net10.0\ReflectionDemo.dll");

        // 2. Display assembly information
        Console.WriteLine("ASSEMBLY INFORMATION");

        Console.WriteLine("Name: " + assembly.GetName().Name);
        Console.WriteLine("Full Name: " + assembly.FullName);
        Console.WriteLine("Location: " + assembly.Location);

        // 3. Get all classes and types
        Console.WriteLine("\nALL TYPES IN ASSEMBLY");

        Type[] types = assembly.GetTypes();

        foreach (Type type in types)
        {
            Console.WriteLine(type.Name);
        }

        Type studentType = assembly.GetType("ReflectionDemo.Student");

        Console.WriteLine("\nSTUDENT METHODS");

        MethodInfo[] methods = studentType.GetMethods();

        foreach (MethodInfo method in methods)
        {
            Console.WriteLine(method.Name);
        }

        Console.WriteLine("\nSTUDENT PROPERTIES");

        PropertyInfo[] properties = studentType.GetProperties();

        foreach (PropertyInfo property in properties)
        {
            Console.WriteLine(property.Name);
        }
    }

}