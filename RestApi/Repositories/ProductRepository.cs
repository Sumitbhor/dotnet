using MySql.Data.MySqlClient;
using ProductAPI.Interfaces;
using ProductAPI.Models;

namespace ProductAPI.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly IConfiguration _configuration;

    public ProductRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private MySqlConnection GetConnection()
    {
        string connectionString =
            _configuration.GetConnectionString("DefaultConnection")!;

        return new MySqlConnection(connectionString);
    }

    // GET ALL PRODUCTS
    public async Task<List<Product>> GetAllAsync()
    {
        var products = new List<Product>();

        using var connection = GetConnection();
        await connection.OpenAsync();

        string query = "SELECT * FROM Products";

        using var command = new MySqlCommand(query, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            products.Add(new Product
            {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Name = reader.GetString(reader.GetOrdinal("Name")),
            Price = reader.GetDecimal(reader.GetOrdinal("Price")),
            Quantity = reader.GetInt32(reader.GetOrdinal("Quantity"))
        });
        }

        return products;
    }

    // GET PRODUCT BY ID
    public async Task<Product?> GetByIdAsync(int id)
    {
        using var connection = GetConnection();
        await connection.OpenAsync();

        string query = "SELECT * FROM Products WHERE Id = @Id";

        using var command = new MySqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Product
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                Quantity = reader.GetInt32(reader.GetOrdinal("Quantity"))
            };
        }

        return null;
    }

    // INSERT PRODUCT
    public async Task<int> CreateAsync(Product product)
    {
        using var connection = GetConnection();
        await connection.OpenAsync();

        string query = """
            INSERT INTO Products (Name, Price, Quantity)
            VALUES (@Name, @Price, @Quantity);
            SELECT LAST_INSERT_ID();
            """;

        using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@Name", product.Name);
        command.Parameters.AddWithValue("@Price", product.Price);
        command.Parameters.AddWithValue("@Quantity", product.Quantity);

        object? result = await command.ExecuteScalarAsync();

        return Convert.ToInt32(result);
    }

    // UPDATE PRODUCT
    public async Task<bool> UpdateAsync(Product product)
    {
        using var connection = GetConnection();
        await connection.OpenAsync();

        string query = """
            UPDATE Products
            SET Name = @Name,
                Price = @Price,
                Quantity = @Quantity
            WHERE Id = @Id
            """;

        using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@Id", product.Id);
        command.Parameters.AddWithValue("@Name", product.Name);
        command.Parameters.AddWithValue("@Price", product.Price);
        command.Parameters.AddWithValue("@Quantity", product.Quantity);

        int rows = await command.ExecuteNonQueryAsync();

        return rows > 0;
    }

    // DELETE PRODUCT
    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = GetConnection();
        await connection.OpenAsync();

        string query = "DELETE FROM Products WHERE Id = @Id";

        using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@Id", id);

        int rows = await command.ExecuteNonQueryAsync();

        return rows > 0;
    }
}