using Open_Library.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Open_Library.Controllers
{
    public class ClientsController : Controller
    {
        private readonly IClientRepository _clients;

        public ClientsController(IClientRepository clients)
        {
            _clients = clients;
        }

        // GET: Clients
        public ActionResult Index()
        {
            ViewBag.clients = _clients.GetClients();
            return View();
        }

        [HttpGet]
        public ActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(string FullName, string Phone, string Email)
        {
            if (ModelState.IsValid)
            {
                _clients.AddClient(FullName, Phone, Email);
                return RedirectToAction("Index");
            }
            return View();
        }
    }
}