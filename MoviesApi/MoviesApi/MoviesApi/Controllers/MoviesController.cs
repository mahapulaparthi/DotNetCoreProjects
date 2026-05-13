using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MoviesApi.Business;
using MoviesApi.Dtos;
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
        [HttpPost]
        [Route("AddMovie")]
        public IActionResult AddMovie(MovieDto movieDto)
        {
            if (!ModelState.IsValid) 
            {   
                return BadRequest(ModelState);  
            }
            try
            {
                bool status = _movieService.AddMovie(movieDto);
                if (status)
                {
                    return Ok("Movie Added Successfully");
                }
                return BadRequest();
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet]
        [Route("GetAllMovies")]
        public IActionResult GetAllMovies()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var Movies = _movieService.GetAllMovies();
            return Ok(Movies);
        }
        [HttpGet]
        [Route("GetMovieByTitle")]
        public IActionResult GetMovieByTile(string Title)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var Movies = _movieService.GetMovieByTitle(Title); 
            return Ok(Movies);
        }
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
                return Ok("");
            }
            return BadRequest("Error While Fetching Movies");
        }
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
