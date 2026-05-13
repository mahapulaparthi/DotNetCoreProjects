using Microsoft.AspNetCore.Mvc;
using MoviesManagementApp.Models;
using MoviesManagementApp.Services;

namespace MoviesManagementApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpGet]
        public IActionResult Login()
        {
            var token = HttpContext.Session.GetString("JWToken");

            if (!string.IsNullOrEmpty(token))
            {
                // Already logged in, redirect to dashboard or homepage
                return RedirectToAction("Index", "Dashboard");
            }

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel login)
        {
            if (!ModelState.IsValid)
                return View(login);

            try
            {
                var token = await _authService.Login(login);

                if (string.IsNullOrEmpty(token))
                {
                    ModelState.AddModelError(string.Empty, "Login failed. Please try again.");
                    return View(login);
                }

                //HttpContext.Session.SetString("JWToken", token);
                // You can also set other session values if needed

                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception ex)
            {
                // Catch any error thrown in AuthService and show in UI
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(login);
            }
        }

        public IActionResult Register()
        {
            return View();
        }
    }
}
