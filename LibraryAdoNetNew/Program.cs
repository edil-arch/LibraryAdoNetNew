using System;
using System.Data.SqlClient;

namespace LibraryAdoNetNew
{
    internal class Program
    {
        static string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;";

        static void Main(string[] args)
        {
            CreateTable();

            while (true)
            {
                Console.WriteLine("\n===== LIBRARY MENU =====");
                Console.WriteLine("1 - Показать книги");
                Console.WriteLine("2 - Добавить книгу");
                Console.WriteLine("3 - Найти книгу");
                Console.WriteLine("4 - Удалить книгу");
                Console.WriteLine("0 - Выход");
                Console.Write("Выберите пункт: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ShowBooks(); break;
                    case "2": AddBook(); break;
                    case "3": FindBook(); break;
                    case "4": DeleteBook(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный пункт меню!"); break;
                }
            }
        }

        static void CreateTable()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Books')
CREATE TABLE Books
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(100),
    Author NVARCHAR(100),
    PublishYear INT,
    Quantity INT
);";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка создания таблицы: " + ex.Message);
            }
        }

        static void ShowBooks()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand("SELECT * FROM Books", conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    Console.WriteLine("\nСписок книг:");

                    bool hasBooks = false;

                    while (reader.Read())
                    {
                        hasBooks = true;
                        Console.WriteLine(
                            reader["Id"] + " | " +
                            reader["Title"] + " | " +
                            reader["Author"] + " | " +
                            reader["PublishYear"] + " | " +
                            reader["Quantity"]);
                    }

                    if (!hasBooks)
                    {
                        Console.WriteLine("Книг пока нет.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка вывода: " + ex.Message);
            }
        }

        static void AddBook()
        {
            try
            {
                Console.Write("Название книги: ");
                string title = Console.ReadLine();

                Console.Write("Автор: ");
                string author = Console.ReadLine();

                Console.Write("Год издания: ");
                int year = int.Parse(Console.ReadLine());

                Console.Write("Количество: ");
                int quantity = int.Parse(Console.ReadLine());

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"INSERT INTO Books 
                                   (Title, Author, PublishYear, Quantity)
                                   VALUES
                                   (@Title, @Author, @PublishYear, @Quantity)";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@Author", author);
                    cmd.Parameters.AddWithValue("@PublishYear", year);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);

                    cmd.ExecuteNonQuery();

                    Console.WriteLine("Книга добавлена!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка добавления: " + ex.Message);
            }
        }

        static void FindBook()
        {
            try
            {
                Console.Write("Введите название книги: ");
                string title = Console.ReadLine();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = "SELECT * FROM Books WHERE Title LIKE @Title";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Title", "%" + title + "%");

                    SqlDataReader reader = cmd.ExecuteReader();

                    Console.WriteLine("\nРезультат поиска:");

                    bool found = false;

                    while (reader.Read())
                    {
                        found = true;
                        Console.WriteLine(
                            reader["Id"] + " | " +
                            reader["Title"] + " | " +
                            reader["Author"] + " | " +
                            reader["PublishYear"] + " | " +
                            reader["Quantity"]);
                    }

                    if (!found)
                    {
                        Console.WriteLine("Книга не найдена.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка поиска: " + ex.Message);
            }
        }

        static void DeleteBook()
        {
            try
            {
                Console.Write("Введите ID книги: ");
                int id = int.Parse(Console.ReadLine());

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = "DELETE FROM Books WHERE Id = @Id";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Id", id);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        Console.WriteLine("Книга удалена!");
                    }
                    else
                    {
                        Console.WriteLine("Книга с таким ID не найдена.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка удаления: " + ex.Message);
            }
        }
    }
}
