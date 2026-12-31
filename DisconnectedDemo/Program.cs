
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

        // =====================================
        // 1. FETCH DATA FROM MYSQL
        // =====================================

        using (MySqlConnection connection =
               new MySqlConnection(connectionString))
        {
            string query =
                "SELECT Id, Name, Course, Marks FROM Students";

            adapter = new MySqlDataAdapter(query, connection);

            adapter.Fill(ds, "Students");
        }

        Console.WriteLine("Database connection closed.");

        // =====================================
        // 2. ACCESS DATASET
        // =====================================

        DataTable table = ds.Tables["Students"];

        // Configure primary key
        table.PrimaryKey = new DataColumn[]
        {
            table.Columns["Id"]
        };

        // Configure temporary IDs
        DataColumn idColumn = table.Columns["Id"];

        idColumn.AutoIncrement = true;
        idColumn.AutoIncrementSeed = -1;
        idColumn.AutoIncrementStep = -1;

        Console.WriteLine("\nOriginal Students:");

        DisplayStudents(table);

        // =====================================
        // 3. INSERT STUDENT IN MEMORY
        // =====================================

        DataRow newStudent = table.NewRow();

        newStudent["Name"] = "Sumit";
        newStudent["Course"] = "Computer Engineering";
        newStudent["Marks"] = 95;

        table.Rows.Add(newStudent);

        Console.WriteLine("\nStudent added in memory.");

        // =====================================
        // 4. UPDATE STUDENT IN MEMORY
        // =====================================

        DataRow student = table.Rows.Find(1);

        if (student != null)
        {
            student["Marks"] = 90;
        }

        Console.WriteLine("Student updated in memory.");

        // =====================================
        // 5. DELETE STUDENT IN MEMORY
        // =====================================

        DataRow deleteStudent = table.Rows.Find(2);

        if (deleteStudent != null)
        {
            deleteStudent.Delete();
        }

        Console.WriteLine("Student deleted in memory.");

        // =====================================
        // 6. DISPLAY MODIFIED DATA
        // =====================================

        Console.WriteLine("\nAfter Memory Operations:");

        DisplayStudents(table);

        // =====================================
        // 7. SAVE CHANGES TO MYSQL
        // =====================================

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

        // =====================================
        // 8. FETCH UPDATED DATABASE RECORDS
        // =====================================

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

    // =====================================
    // DISPLAY STUDENTS
    // =====================================

    static void DisplayStudents(DataTable table)
    {
        foreach (DataRow row in table.Rows)
        {
            // Ignore deleted rows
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
