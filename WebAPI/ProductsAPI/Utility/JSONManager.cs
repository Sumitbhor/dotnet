namespace Transflower.Utility;
using Transflower.Models;
using System.Text;
using System.Text.Json;

public class JsonManager
{
    

    // Read products from JSON file
    public async  static Task<List<Product>> ReadProducts(string filePath)
    {
        // JSON serialization settings
        var options = new JsonSerializerOptions{ WriteIndented = true};
            if (!File.Exists(filePath))
            {
                return new List<Product>();
            }
            string json = await File.ReadAllTextAsync(filePath);
            return JsonSerializer.Deserialize<List<Product>>(json, options) ?? new List<Product>();
    }

    // Save products into JSON file
    public async static Task SaveProducts(string filePath,List<Product> products)
    {
        // JSON serialization settings
        var options = new JsonSerializerOptions{ WriteIndented = true};
        string json = JsonSerializer.Serialize(products, options);
        await File.WriteAllTextAsync(filePath, json);
    }
}