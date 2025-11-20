using System.Web.Mvc;

namespace Project1.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            // Redirect to Books page as default
            return RedirectToAction("Index", "Books");
        }

        // GET: Home/About
        public ActionResult About()
        {
            return View();
        }
    }
}