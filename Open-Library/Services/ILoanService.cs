using Open_Library.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Open_Library.Services
{
    internal interface ILoanService
    {
        OperationResult AddLoan(int bookId, int clientId);
        OperationResult ReturnLoan(int loanId);
        OperationResult DetailsLoan(int loanId);
        IEnumerable<LoanListItem> GetLoans();
    }
}
