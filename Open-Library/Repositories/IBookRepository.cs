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

    public interface IBookRepository
    {
        List<Book> GetBooks();

        Book GetBookById(int id);

        void AddBook(string Title, string Author, string Description);

        void EditDescription(int id, string newDescription);
    }
}