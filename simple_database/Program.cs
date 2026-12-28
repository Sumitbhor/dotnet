using MySql.Data.MySqlClient;
class Program
{
    static void Main()
    {
        // 1. Connection String
        string connectionString =
            "Server=localhost;Database=CatalogDB;Uid=root;Pwd=Root123;";

        // 2. Create Connection
        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            // 3. Open Connection
            connection.Open();

            // 4. Write SQL Query
            string query = "SELECT * FROM products";

            // 5. Create Command
            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                // 6. Execute Query
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    // 7. Read Data
                    while (reader.Read())
                    {
                        Console.WriteLine(
                            reader["Id"] + " " +
                            reader["Name"] + " " +
                            reader["Price"]
                        );
                    }
                }
            }

            // string query = "insert into products (Id , Name , Price )value (@id, @Name, @Price)";
            // MySqlCommand command = new MySqlCommand(query, connection);

            // command.Parameters.AddWithValue("@id", 2);
            // command.Parameters.AddWithValue("@Name", "laptop");
            // command.Parameters.AddWithValue("@Price", 55000);

            // command.ExecuteNonQuery();


        }
    }
}