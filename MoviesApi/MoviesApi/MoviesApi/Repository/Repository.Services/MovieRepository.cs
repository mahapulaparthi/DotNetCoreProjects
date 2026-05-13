using Microsoft.EntityFrameworkCore;
using MoviesApi.Repository.Repository.Models;

namespace MoviesApi.Repository.Repository.Services
{
    public class MovieRepository : IMovieRepository
    {
        private readonly MovieDbContext _db;
        public MovieRepository(MovieDbContext db)
        {
            _db = db;
        }

        public bool AddMovie(Movie movie)
        {
            try
            {
                _db.Movies.Add(movie);
                _db.SaveChanges();
            }
            catch(Exception ex)
            {
            }
            return true;
        }

        public bool DeleteMovie(string movieCode)
        {
            bool status = false;
            var movie = _db.Movies.FirstOrDefault(m => m.Movie_Code == movieCode);
            if (movie != null)
            {
                _db.Movies.Remove(movie);
                _db.SaveChanges();
                status = true;
            }
            return status;
        }

        public List<Movie> GetAllMovies()
        {
            return _db.Movies
                .Include(m => m.Director)
                .Include(m => m.Genre)
                .Include(m => m.MovieActors)
                .ThenInclude(ma=>ma.Actor)
                .ToList();
        }

        public List<Movie> GetMovieByTitle(string Title)
        {
            return _db.Movies.Where(m => m.Title.Contains(Title))
                .Include(m => m.Director)             
                .Include(m => m.Genre)                
                .Include(m => m.MovieActors)        
                .ThenInclude(ma => ma.Actor)      
                .ToList();
        }

        public bool UpdateMovieDetails(string movieCode,Movie updateMovie)
        {
            bool status = false;
            var existingMovie = _db.Movies.FirstOrDefault(m => m.Movie_Code == movieCode);
            if (existingMovie != null)
            {
                existingMovie.Movie_Code = updateMovie.Movie_Code;
                existingMovie.Title = updateMovie.Title;
                existingMovie.MovieActors = updateMovie.MovieActors;
                existingMovie.Director = updateMovie.Director;
                existingMovie.Genre = updateMovie.Genre;
                existingMovie.Duration = updateMovie.Duration;
                existingMovie.ReleasedDate = updateMovie.ReleasedDate;
                existingMovie.Rating = updateMovie.Rating;
                _db.Movies.Update(existingMovie);
                _db.SaveChanges();
                status = true;
            }
            return status;
        }
    }
}
