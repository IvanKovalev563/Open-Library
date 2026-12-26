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
        // GET: Loans
        public ActionResult Index()
        {
            var loans = Repositories.LoanRepository.GetLoanList();
            return View(loans);
        }

        public ActionResult Details(int id)
        {
            var loanDetails = new LoanDetailsModel
            {
                Loan = Repositories.LoanRepository.GetLoanById(id),
                Client = Repositories.ClientRepository.GetClientById(Repositories.LoanRepository.GetLoanById(id).ClientId),
                Book = Repositories.BookRepository.GetBookById(Repositories.LoanRepository.GetLoanById(id).BookId)
            };
            return View(loanDetails);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Return(int id)
        {
            Repositories.LoanRepository.ReturnLoan(id);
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
                Repositories.LoanRepository.AddLoan(model.BookId, model.ClientId);
                return RedirectToAction("Index", "Loans");
            }
            FillLists(model);
            return View(model);
        }

        private void FillLists(CheckoutViewModel model)
        {
            model.Clients = Repositories.ClientRepository.GetClients().Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.FullName
            });

            model.Books = Repositories.BookRepository.GetBooks().Select(b => new SelectListItem
            {
                Value = b.Id.ToString(),
                Text = b.Title
            });
        }

    }
}