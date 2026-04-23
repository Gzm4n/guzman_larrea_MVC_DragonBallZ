using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace guzman_larrea_MVC_DragonBallZ.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Examen del primer progreso: MVC Dragon Ball Z";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Guzmán Lia, Eduardo Larrea";

            return View();
        }
    }
}