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
        [HttpGet]
        public ActionResult Add()
        {
            var model = new ViewModels.CheckoutViewModel();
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