using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace MVC_Labs.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
