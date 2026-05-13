using Microsoft.AspNetCore.Mvc;
using MoviesManagementApp.Models;
using MoviesManagementApp.Services;

namespace MoviesManagementApp.Controllers
{
    public class MovieController : Controller
    {
        private readonly IMovieService _movieService;

        public MovieController(IMovieService movieService)
        {
            _movieService = movieService;
        }
        public async Task<IActionResult> Index()
        {
            ViewBag.ActivePage = "Movie";
            var movies =await _movieService.GetAllMovies();
            return View(movies);
        }
    }
}
