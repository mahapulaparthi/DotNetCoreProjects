using MoviesManagementApp.Models;

namespace MoviesManagementApp.Services
{
    public interface IMovieService
    {
        public Task<List<MovieResponse>> GetAllMovies();
    }
}
