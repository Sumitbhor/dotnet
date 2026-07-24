namespace fileManager ;
using   System.Text.Json;
using HR ;

class FileManager
{
    public static void serialize(List<Employee> employees, string filename)
    {
        var options = new JsonSerializerOptions { 
            IncludeFields = true,
            WriteIndented = true
            
            };
        var employeesJson = JsonSerializer.Serialize(employees, options);
        File.WriteAllText(filename, employeesJson);
    }

    public static List<Employee> deserialize(string filename)
    {
        string employeesJson = File.ReadAllText(filename);
        var options = new JsonSerializerOptions { 
            IncludeFields = true,
            WriteIndented = true
            
            };
        List<Employee> employees = JsonSerializer.Deserialize<List<Employee>>(employeesJson, options);

        return employees;
    }


}