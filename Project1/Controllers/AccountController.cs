using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Project1.DAL;
using Project1.Models;

namespace Project1.Controllers
{
    public class AccountController : Controller
    {
        private UserDAL userDAL = new UserDAL();

        // GET: Account/Login
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            if (ModelState.IsValid)
            {
                User user = userDAL.LoginUser(model);

                if (user != null)
                {
                    // Create authentication cookie
                    FormsAuthentication.SetAuthCookie(user.Username, model.RememberMe);

                    // Store user info in session
                    Session["UserId"] = user.UserId;
                    Session["Username"] = user.Username;
                    Session["FullName"] = user.FullName;

                    TempData["SuccessMessage"] = "Welcome back, " + user.FullName + "!";

                    // Redirect to return URL or home
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    return RedirectToAction("Index", "Books");
                }
                else
                {
                    ModelState.AddModelError("", "Invalid username/email or password");
                }
            }

            return View(model);
        }

        // GET: Account/Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check if username already exists
                if (userDAL.UsernameExists(model.Username))
                {
                    ModelState.AddModelError("Username", "Username already exists");
                    return View(model);
                }

                // Check if email already exists
                if (userDAL.EmailExists(model.Email))
                {
                    ModelState.AddModelError("Email", "Email already registered");
                    return View(model);
                }

                // Register user
                bool success = userDAL.RegisterUser(model);

                if (success)
                {
                    TempData["SuccessMessage"] = "Registration successful! Please login.";
                    return RedirectToAction("Login");
                }
                else
                {
                    ModelState.AddModelError("", "Registration failed. Please try again.");
                }
            }

            return View(model);
        }

        // GET: Account/Logout
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();

            TempData["SuccessMessage"] = "You have been logged out successfully.";
            return RedirectToAction("Login");
        }

        // Helper method to check if user is logged in
        public static bool IsUserLoggedIn(HttpSessionStateBase session)
        {
            return session["UserId"] != null;
        }

        // Helper method to get current user ID
        public static int? GetCurrentUserId(HttpSessionStateBase session)
        {
            return session["UserId"] as int?;
        }
    }
}