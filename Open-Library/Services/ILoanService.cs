using Open_Library.Models;
using Open_Library.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Open_Library.Services
{
    public interface ILoanService
    {
        OperationResult AddLoan(int bookId, int clientId);
        OperationResult ReturnLoan(int loanId);
        LoanDetailsModel DetailsLoan(int loanId);
        IEnumerable<LoanListItem> GetLoans();
    }
}
