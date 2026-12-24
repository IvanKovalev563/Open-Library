using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using Dapper;
using Npgsql;
using Open_Library.Models;

namespace Open_Library.Repositories
{

    public class BookRepository
    {
        public static List<Book> GetBooks()
        {
            var connectionString = ConfigurationManager.ConnectionStrings["OpenLibrary"].ConnectionString;
            using (var db = new NpgsqlConnection(connectionString))
            {
                var books = db.Query<Book>(
                    "SELECT * FROM books"
                    ).ToList();
                return books;
            }
        }

        public static Book GetBookById(int id)
        {
            var connectionString = ConfigurationManager.ConnectionStrings["OpenLibrary"].ConnectionString;
            using (var db = new NpgsqlConnection(connectionString))
            {
                var book = db.QueryFirstOrDefault<Book>(
                    "SELECT * FROM books WHERE id = @Id",
                    new { Id = id }
                );
                return book;
            }
        }

        public static void AddBook(string Title, string Author, string Description)
        {
            var connectionString = ConfigurationManager.ConnectionStrings["OpenLibrary"].ConnectionString;
            using (var db = new NpgsqlConnection(connectionString))
            {
                db.Execute(
                    "INSERT INTO books (title, author, description) " +
                    "VALUES (@Title, @Author, @Description)",
                    new { Title = Title, Author = Author, Description = Description }
                );
            }
        }

        public static void EditDescription(int id, string newDescription)
        {
            var connectionString = ConfigurationManager.ConnectionStrings["OpenLibrary"].ConnectionString;
            using (var db = new NpgsqlConnection(connectionString))
            {
                db.Execute(
                    "UPDATE books " +
                    "SET description = @NewDescription " +
                    "WHERE id = @Id",
                    new { NewDescription = newDescription, Id = id }
                );
            }
        }
    }
}