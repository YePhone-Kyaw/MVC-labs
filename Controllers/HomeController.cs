using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace MVC_Labs.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            HttpContext.Session.SetString("MyTimeSession", DateTime.Now.ToString());

            // Survive the passing data from action to action for one time
            TempData["MyTimeTemp"] = DateTime.Now.ToString();
            
            // Won't Survive the passing data from action to action
            ViewBag.MyTime = DateTime.Now.ToString();
            return RedirectToAction("Home", "Home");
        }
        public IActionResult Home()
        {
            // ViewData["MyTime"] = DateTime.Now.ToString();
            ViewBag.SessionTime = HttpContext.Session.GetString("MyTimeSession");
            ViewBag.TempTime = TempData["MyTimeTemp"];
            ViewBag.MyTime = DateTime.Now.ToString();
            return View();
        }
    }
}
