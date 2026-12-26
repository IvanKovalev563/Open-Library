using Npgsql;
using Open_Library.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Open_Library.Repositories
{
    public interface IClientRepository
    {
        List<Client> GetClients();

        Client GetClientById(int id);

        void AddClient(string FullName, string Phone, string Email);

    }
}