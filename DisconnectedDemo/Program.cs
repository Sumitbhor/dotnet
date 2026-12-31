
using System;
using System.Data;
using MySql.Data.MySqlClient;

class Program
{
    static string connectionString =
        "Server=localhost;Database=CollegeDB;Uid=root;Pwd=Root123;";

    static void Main()
    {
        DataSet ds = new DataSet();

        MySqlDataAdapter adapter;

        using (MySqlConnection connection =
               new MySqlConnection(connectionString))
        {
            string query =
                "SELECT Id, Name, Course, Marks FROM Students";

            adapter = new MySqlDataAdapter(query, connection);

            adapter.Fill(ds, "Students");
        }

        Console.WriteLine("Database connection closed.");

        DataTable table = ds.Tables["Students"];

        table.PrimaryKey = new DataColumn[]
        {
            table.Columns["Id"]
        };

        DataColumn idColumn = table.Columns["Id"];

        idColumn.AutoIncrement = true;
        idColumn.AutoIncrementSeed = -1;
        idColumn.AutoIncrementStep = -1;

        Console.WriteLine("\nOriginal Students:");

        DisplayStudents(table);

        DataRow newStudent = table.NewRow();

        newStudent["Name"] = "Sumit";
        newStudent["Course"] = "Computer Engineering";
        newStudent["Marks"] = 95;

        table.Rows.Add(newStudent);

        Console.WriteLine("\nStudent added in memory.");

        DataRow student = table.Rows.Find(1);

        if (student != null)
        {
            student["Marks"] = 90;
        }

        Console.WriteLine("Student updated in memory.");

        DataRow deleteStudent = table.Rows.Find(2);

        if (deleteStudent != null)
        {
            deleteStudent.Delete();
        }

        Console.WriteLine("Student deleted in memory.");

        Console.WriteLine("\nAfter Memory Operations:");

        DisplayStudents(table);
        using (MySqlConnection connection =
               new MySqlConnection(connectionString))
        {
            adapter.SelectCommand.Connection = connection;

            using (MySqlCommandBuilder builder =
                   new MySqlCommandBuilder(adapter))
            {
                connection.Open();

                int rowsAffected = adapter.Update(ds, "Students");

                Console.WriteLine(
                    $"\nRows affected: {rowsAffected}"
                );
            }
        }

        Console.WriteLine("\nChanges successfully saved to MySQL!");

        DataSet finalDataSet = new DataSet();

        using (MySqlConnection connection =
               new MySqlConnection(connectionString))
        {
            adapter.SelectCommand.Connection = connection;

            adapter.Fill(finalDataSet, "Students");
        }

        Console.WriteLine("\nFinal Database Records:");

        DisplayStudents(finalDataSet.Tables["Students"]);
    }

    static void DisplayStudents(DataTable table)
    {
        foreach (DataRow row in table.Rows)
        {
 
            if (row.RowState == DataRowState.Deleted)
            {
                continue;
            }

            Console.WriteLine(
                $"{row["Id"]} | {row["Name"]} | " +
                $"{row["Course"]} | {row["Marks"]}"
            );
        }
    }
}
