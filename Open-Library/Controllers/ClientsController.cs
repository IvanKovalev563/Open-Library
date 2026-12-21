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
        // GET: Clients
        public ActionResult Index()
        {
            ViewBag.clients = ClientRepository.GetClients();
            return View();
        }

        // POST: Clients
        public ActionResult Add()
        {
            return View();
        }
    }
}