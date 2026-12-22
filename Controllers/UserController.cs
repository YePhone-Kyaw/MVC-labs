using Microsoft.AspNetCore.Mvc;
using MVC_Labs.Models;

namespace MVC_Labs.Controllers
{
    public class UserController : Controller
    {
        public IActionResult LoadUser()
        {
            return View();
        }

        public IActionResult EnterUser()
        {
            return View("EnterUser");
        }

        public IActionResult Submit(User user)
        {
            return View("LoadUser", user);
        }

        // If the Property names and html input name are same, we can you the above method.

        //public IActionResult Submit()
        //{
        //    User user = new User();
        //    user.UserCode = Request.Form["UserCode"];
        //    user.UserName = Request.Form["UserName"];
        //    return View("LoadUser", user);
        //}
    }
}
