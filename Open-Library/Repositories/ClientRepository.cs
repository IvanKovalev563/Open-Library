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

    public class ClientRepository
    {
        public static List<Client> GetClients()
        {
            var connectionString = ConfigurationManager.ConnectionStrings["OpenLibrary"].ConnectionString;
            using (var db = new NpgsqlConnection(connectionString))
            {
                var clients = db.Query<Client>(
                    "SELECT * FROM clients"
                    ).ToList();
                return clients;
            }
        }

        public static Client GetClientById(int id)
        {
            var connectionString = ConfigurationManager.ConnectionStrings["OpenLibrary"].ConnectionString;
            using (var db = new NpgsqlConnection(connectionString))
            {
                var client = db.QueryFirstOrDefault<Client>(
                    "SELECT * " +
                    "FROM clients " +
                    "WHERE id = @Id",
                    new { Id = id }
                );
                return client;
            }
        }

        public static void AddClient(string FullName, string Phone, string Email)
        {
            var connectionString = ConfigurationManager.ConnectionStrings["OpenLibrary"].ConnectionString;
            using (var db = new NpgsqlConnection(connectionString))
            {
                db.Execute(
                    "INSERT INTO clients (full_name, phone, email) " +
                    "VALUES (@FullName, @Phone, @Email)",
                    new { FullName = FullName, Phone = Phone, Email = Email }
                );
            }
        }
    }
}