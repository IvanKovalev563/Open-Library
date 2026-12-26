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

    public interface ILoanRepository
    {
        List<Loan> GetLoans();

        List<LoanListItem> GetLoanList();

        Loan GetLoanById(int id);

        void AddLoan(int? BookId, int? ClientId);

        void ReturnLoan(int loanId);
    }
}