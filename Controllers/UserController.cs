using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using MVC_Labs.Models;

namespace MVC_Labs.Controllers
{
    public class UserBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var form = bindingContext.HttpContext.Request.Form;

            var obj = new User
            {
                UserCode = form["txtUserCode"],
                UserName = form["txtUserName"],
            };

            bindingContext.Result = ModelBindingResult.Success(obj);

            return Task.CompletedTask;         
        }
    }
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

        [HttpPost]
        public IActionResult Submit([ModelBinder(typeof(UserBinder))] User user)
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
