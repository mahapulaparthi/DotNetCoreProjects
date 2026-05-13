using Microsoft.AspNetCore.Mvc;

namespace MoviesManagementApp.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.ActivePage = "About";
            return View();
        }
    }
}
