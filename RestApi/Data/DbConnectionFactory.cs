using MySql.Data.MySqlClient;

namespace ProductAPI.Data;

public class DbConnectionFactory
{
    private readonly IConfiguration _configuration;

    // Constructor Dependency Injection
    public DbConnectionFactory(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    // Create Database Connection
    public MySqlConnection GetConnection()
    {
        string connectionString =
            _configuration.GetConnectionString("DefaultConnection")!;

        return new MySqlConnection(connectionString);
    }
}