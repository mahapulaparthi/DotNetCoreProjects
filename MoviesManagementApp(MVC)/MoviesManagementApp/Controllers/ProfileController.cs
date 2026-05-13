using Microsoft.AspNetCore.Mvc;

namespace MoviesManagementApp.Controllers
{
    public class ProfileController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.ActivePage = "Profile";
            return View();
        }
    }
}
