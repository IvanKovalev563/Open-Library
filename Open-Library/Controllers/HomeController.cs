using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Open_Library.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Open Library";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Contact to dev";

            return View();
        }
    }
}