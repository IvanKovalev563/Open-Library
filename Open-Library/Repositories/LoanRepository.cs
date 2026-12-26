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

    public class LoanRepository
    {
        public static List<Loan> GetLoans()
        {
            var connectionString = ConfigurationManager.ConnectionStrings["OpenLibrary"].ConnectionString;
            using (var db = new NpgsqlConnection(connectionString))
            {
                var loans = db.Query<Loan>(
                    "SELECT * FROM loans"
                    ).ToList();
                return loans;
            }
        }

        public static List<LoanListItem> GetLoanList()
        {
            var connectionString = ConfigurationManager.ConnectionStrings["OpenLibrary"].ConnectionString;
            using (var db = new NpgsqlConnection(connectionString))
            {
                const string sql = @"
                SELECT l.id, l.book_id, b.title AS book_title,
                       l.client_id, c.full_name AS client_name,
                       l.loaned_at, l.returned_at
                FROM loans l
                JOIN books   b ON b.id = l.book_id
                JOIN clients c ON c.id = l.client_id
                ORDER BY l.loaned_at DESC, l.id DESC;";

                return db.Query<LoanListItem>(sql).ToList();
            }
        }

        public static Loan GetLoanById(int id)
        {
            var connectionString = ConfigurationManager.ConnectionStrings["OpenLibrary"].ConnectionString;
            using (var db = new NpgsqlConnection(connectionString))
            {
                var loan = db.QueryFirstOrDefault<Loan>(
                    "SELECT * FROM loans " +
                    "WHERE id = @Id",
                    new { Id = id }
                );
                return loan;
            }
        }

        public static void AddLoan(int? BookId, int? ClientId)
        {
            var connectionString = ConfigurationManager.ConnectionStrings["OpenLibrary"].ConnectionString;
            using (var db = new NpgsqlConnection(connectionString))
            {
                db.Execute(
                    "INSERT INTO loans (book_id, client_id, loaned_at) " +
                    "VALUES (@BookId, @ClientId, @LoanedAt)",
                    new { BookId = BookId, ClientId = ClientId, LoanedAt = DateTime.Now }
                );
            }
        }

        public static void ReturnLoan(int loanId)
        {
            var connectionString = ConfigurationManager.ConnectionStrings["OpenLibrary"].ConnectionString;
            using (var db = new NpgsqlConnection(connectionString))
            {
                db.Execute(
                    "UPDATE loans SET returned_at = @ReturnedAt WHERE id = @LoanId",
                    new { ReturnedAt = DateTime.Now, LoanId = loanId }
                );
            }
        }
    }
}