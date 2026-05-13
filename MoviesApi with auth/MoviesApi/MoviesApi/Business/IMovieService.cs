using MoviesApi.Dtos;
using MoviesApi.Repository.Repository.Models;

namespace MoviesApi.Business
{
    public interface IMovieService
    {
        public bool AddMovie(MovieDto movieDto);
        public List<MovieResponse> GetAllMovies();
        public List<MovieResponse> GetMovieByTitle(string Title);
        public bool UpdateMovie(string MovieCode, MovieResponse updateDto);
    }
}
