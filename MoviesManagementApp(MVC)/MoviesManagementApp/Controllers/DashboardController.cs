using Microsoft.AspNetCore.Mvc;

namespace MoviesManagementApp.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.ActivePage = "Dashboard";
            return View();
        }
    }
}
