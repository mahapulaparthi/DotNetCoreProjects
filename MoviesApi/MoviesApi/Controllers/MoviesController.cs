using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviesApi.Business;
using MoviesApi.Dtos;
using MoviesApi.Exceptions;
using MoviesApi.Repository.Repository.Services;

namespace MoviesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;
        private readonly IMovieRepository _movieRepository;
        public MoviesController(IMovieService movieService,IMovieRepository movieRepository)
        {
            _movieService = movieService;
            _movieRepository = movieRepository;
        }
        [Authorize(Roles = "admin")]
        [HttpPost]
        [Route("AddMovie")]
        public IActionResult AddMovie(MovieDto movieDto)
        {
            if (!ModelState.IsValid) 
            {   
                return BadRequest(ModelState);  
            }
           
            bool status = _movieService.AddMovie(movieDto);
            if (status)
            {
                return Ok("Movie Added Successfully");
            }
            return BadRequest("Movie is not addded");
        }
        [Authorize(Roles = "admin,user")]
        [HttpGet]
        [Route("GetAllMovies")]
        public IActionResult GetAllMovies()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var Movies = _movieService.GetAllMovies();
            if(Movies!=null)
                return Ok(Movies);
            throw new NoMoviesAvailableException("No Movies Available");
        }
        [Authorize(Roles = "admin,user")]
        [HttpGet]
        [Route("GetMovieByTitle")]
        public IActionResult GetMovieByTitle(string Title)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var Movies = _movieService.GetMovieByTitle(Title);
            return Ok(Movies);
        }
        [Authorize(Roles = "admin")]
        [HttpPut]
        [Route("UpdateMovie")]
        public IActionResult UpdateMovie(string movieCode,MovieResponse updatedMovieDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            bool status = _movieService.UpdateMovie(movieCode, updatedMovieDto);
            if (status)
            {
                return Ok("Movie Updated");
            }
            return BadRequest("Error updating Movies");
        }
        [Authorize(Roles = "admin")]
        [HttpDelete]
        [Route("DeleteMovie")]
        public IActionResult DeleteMovie(string movieCode)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            bool status = _movieRepository.DeleteMovie(movieCode);
            if (status)
            {
                return Ok("Movie Deleted Successfully");
            }
            return BadRequest("Error deleting movie");
        }
    }
}
