using Open_Library.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Open_Library.Repositories;
using Open_Library.Services;

namespace Open_Library.Controllers
{
    public class LoansController : Controller
    {
        private readonly ILoanService _loanService;

        private readonly IClientRepository _clients;
        private readonly IBookRepository _books;

        public LoansController(ILoanService loanService, IClientRepository clients, IBookRepository books)
        {
            _loanService = loanService;
            _clients = clients;
            _books = books;
        }
        // GET: Loans
        public ActionResult Index()
        {
            var loans = _loanService.GetLoans();
            return View(loans);
        }

        public ActionResult Details(int id)
        {
            var loanDetails = _loanService.DetailsLoan(id);
            return View(loanDetails);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Return(int id)
        {
            _loanService.ReturnLoan(id);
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
                _loanService.AddLoan(model.BookId.Value, model.ClientId.Value);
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