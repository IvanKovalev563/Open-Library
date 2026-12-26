using Open_Library.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Open_Library.Repositories;

namespace Open_Library.Controllers
{
    public class LoansController : Controller
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IClientRepository _clients;
        private readonly IBookRepository _books;

        public LoansController(ILoanRepository loanRepository, IClientRepository clients, IBookRepository books)
        {
            _loanRepository = loanRepository;
            _clients = clients;
            _books = books;
        }
        // GET: Loans
        public ActionResult Index()
        {
            var loans = _loanRepository.GetLoanList();
            return View(loans);
        }

        public ActionResult Details(int id)
        {
            var loanDetails = new LoanDetailsModel
            {
                Loan = _loanRepository.GetLoanById(id),
                Client = _clients.GetClientById(_loanRepository.GetLoanById(id).ClientId),
                Book = _books.GetBookById(_loanRepository.GetLoanById(id).BookId)
            };
            return View(loanDetails);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Return(int id)
        {
            _loanRepository.ReturnLoan(id);
            return RedirectToAction("Details", new { id = id });
        }

        [HttpGet]
        public ActionResult Add()
        {
            var model = new ViewModels.CheckoutViewModel();
            FillLists(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(ViewModels.CheckoutViewModel model)
        {
            if (ModelState.IsValid)
            {
                _loanRepository.AddLoan(model.BookId, model.ClientId);
                return RedirectToAction("Index", "Loans");
            }
            FillLists(model);
            return View(model);
        }

        private void FillLists(CheckoutViewModel model)
        {
            model.Clients = _clients.GetClients().Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.FullName
            });

            model.Books = _books.GetBooks().Select(b => new SelectListItem
            {
                Value = b.Id.ToString(),
                Text = b.Title
            });
        }

    }
}