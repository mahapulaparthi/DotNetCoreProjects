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
                //int? genre_Id=CheckGenre(movie.Genre.GenreName);
                //int? director_Id = CheckDirector(movie.Director.DirectorName);
                //int? actor_Id = CheckActor();
                //if (genre_Id!=null)
                //{
                //    movie.Genre_ID = (int)genre_Id;
                //}
                //if(director_Id!=null)
                //{
                //    movie.Director_ID = (int)director_Id;
                //}
                _db.Movies.Add(movie);
                _db.SaveChanges();
                return true;
            }
            catch(Exception ex)
            {
                return false;
                throw;
            }
        }
        //public bool CheckMovie(string movieCode)
        //{
        //    bool status = false;
        //    var movie = _db.Movies.FirstOrDefault(m => m.Movie_Code == movieCode);
        //    if(movie!=null)
        //    {
        //        status = true;
        //    }
        //    return status;
        //}
        //public int CheckGenre(string genreName)
        //{
        //    var genre = _db.Genres.FirstOrDefault(g => g.GenreName == genreName);
        //    return genre.Genre_ID;
        //}
        //public int CheckDirector(string directorName)
        //{
        //    var director = _db.Directors.FirstOrDefault(d => d.DirectorName == directorName);
        //    return director.Director_ID;
        //}
        //public int CheckActor(string actorName)
        //{
        //    var actor = _db.Actors.FirstOrDefault(a => a.Name == actorName);
        //    return actor.Actor_ID;
        //}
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
