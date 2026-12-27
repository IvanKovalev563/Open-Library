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
    public class LoanRepository : ILoanRepository
    {
        public List<Loan> GetLoans()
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

        public List<LoanListItem> GetLoanList()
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

        public Loan GetLoanById(int id)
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

        public bool TryAdd(int? BookId, int? ClientId)
        {
            var connectionString = ConfigurationManager.ConnectionStrings["OpenLibrary"].ConnectionString;
            const string sql = @"
            INSERT INTO loans (book_id, client_id)
            SELECT b.id, @ClientId
            FROM books b
            WHERE b.id = @BookId AND NOT EXISTS (
                SELECT 1 FROM loans l
                WHERE l.book_id = b.id AND l.returned_at IS NULL
            )";
            try
            {
                using (var db = new NpgsqlConnection(connectionString))
                {
                    var affected = db.Execute(sql, new { BookId, ClientId });
                    return affected == 1;
                }
            }
            catch (PostgresException ex)
            when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                return false;
            }
        }

        public bool TryReturn(int loanId)
        {
            var connectionString = ConfigurationManager.ConnectionStrings["OpenLibrary"].ConnectionString;
            const string sql = @"
            UPDATE loans
            SET returned_at = now()
            WHERE book_id = @book_id AND returned_at IS NULL";
            using (var db = new NpgsqlConnection(connectionString))
            {
                var affected = db.Execute(sql, new { book_id = loanId });
                return affected == 1;
            }
        }
    }
}