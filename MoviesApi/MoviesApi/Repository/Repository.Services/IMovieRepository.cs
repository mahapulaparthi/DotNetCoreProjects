using MoviesApi.Dtos;
using MoviesApi.Repository.Repository.Models;

namespace MoviesApi.Repository.Repository.Services
{
    public interface IMovieRepository
    {
        public bool AddMovie(Movie movie);
        public List<Movie> GetAllMovies();
        public List<Movie> GetMovieByTitle(string Title);
        public bool UpdateMovieDetails(string movieCode,Movie update);
        public bool DeleteMovie(string movieCode);
        public bool CheckMovie(string movieCode);
    }
}
