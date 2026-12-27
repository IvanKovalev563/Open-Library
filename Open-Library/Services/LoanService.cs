using Open_Library.Models;
using Open_Library.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Open_Library.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loans;
        private readonly IClientRepository _clients;
        private readonly IBookRepository _books;

        public LoanService(ILoanRepository loanRepository, IClientRepository clients, IBookRepository books)
        {
            _loans = loanRepository;
            _clients = clients;
            _books = books;
        }
        public OperationResult AddLoan(int bookId, int clientId)
        {
            if (_books.GetBookById(bookId) == null)
                return OperationResult.Fail("Book not found.");
            if (_clients.GetClientById(clientId) == null)
                return OperationResult.Fail("Client not found.");

            return _loans.TryAdd(bookId, clientId)
                ? OperationResult.Ok() 
                : OperationResult.Fail("Failed to add loan.");
        }

        public OperationResult ReturnLoan(int loanId)
        {
            if (_loans.GetLoanById(loanId) == null)
                return OperationResult.Fail("Loan not found.");
            return _loans.TryReturn(loanId)
                ? OperationResult.Ok()
                : OperationResult.Fail("Failed to return loan.");
        }

        public OperationResult DetailsLoan(int loanId)
        {
            var loan = _loans.GetLoanById(loanId);
            var client = _clients.GetClientById(loan.ClientId);
            var book = _books.GetBookById(loan.BookId);

            if (loan == null)
                return OperationResult.Fail("Loan not found.");
            if (client == null || book == null)
                return OperationResult.Fail("Client or Book not found.");

            return OperationResult.Ok();
        }

        public IEnumerable<LoanListItem> GetLoans()
        {
            return _loans.GetLoanList();
        }
    }
}