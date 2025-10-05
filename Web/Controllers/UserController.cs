using Microsoft.AspNetCore.Mvc;

namespace FASHIONEST_ASP.NET_MVC_.Controllers
{
    public class UserController : Controller
    {
        // GET: /User/Login
        public ActionResult Login()
        {
            // Action method for displaying the login form
            return View("login");
        }

        // POST: /User/Login
       // [HttpPost]
        //public ActionResult Login(string username, string password)
        //{
        //    // Action method for handling the login form submission
        //    // Validate username and password, authenticate user
        //    // Redirect to appropriate page based on authentication result
        //    // Example: return RedirectToAction("Index", "Home");
        //}

        // GET: /User/Register
        public ActionResult SignUp()
        {
            // Action method for displaying the registration form
            return View("SignUp");
        }

        // POST: /User/Register
        //[HttpPost]
        //public ActionResult Register(string username, string email, string password)
        //{
        //    // Action method for handling the registration form submission
        //    // Validate registration information, create new user
        //    // Redirect to appropriate page based on registration result
        //    // Example: return RedirectToAction("Index", "Home");
        //}

        
    }
}
