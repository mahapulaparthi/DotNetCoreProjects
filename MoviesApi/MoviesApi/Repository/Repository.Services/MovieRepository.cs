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
            bool status = false;
            try
            {
                int directorId = GetDirectorID(movie.Director.DirectorName);
                if(directorId!=0)
                {
                    movie.Director= _db.Directors.First(d => d.Director_ID == directorId); 
                }

                var genreList = new List<Genre>();
                foreach (var genre in movie.Genres)
                {
                    int genreId = GetGenreID(genre.GenreName);
                    if(genreId!=0)
                    {
                        Genre existingGenre = _db.Genres.First(g => g.Genre_ID == genreId);
                        genreList.Add(existingGenre);
                    }
                    else
                    {
                        genreList.Add(genre);
                    }
                }
                movie.Genres = genreList;

                var actors = new List<MovieActor>();
                foreach (var actor in movie.MovieActors)
                {
                    int actorId = GetActorID(actor.Actor.Name);
                    if (actorId != 0)
                    {
                        var existingActor = _db.Actors.First(a => a.Actor_ID == actorId);
                        var existingMovieActor = _db.MovieActors.First(ma => ma.Actor_ID == actorId);
                        actors.Add(new MovieActor
                        {
                            Actor_ID = actorId,
                            Actor = existingActor,
                            RoleType = existingMovieActor.RoleType,
                            Movie = movie
                        });
                    }
                    else
                    { 
                        actors.Add(actor);
                    }
                }
                movie.MovieActors = actors;

                _db.Movies.Add(movie);
                _db.SaveChanges();
                status=true;
            }
            catch(Exception ex)
            {
                throw;
            }
            return status;
        }
        public bool CheckMovie(string movieCode)
        {
            bool status = false;
            var movie = _db.Movies.FirstOrDefault(m => m.Movie_Code == movieCode);
            if (movie != null)
            {
                status = true;
            }
            return status;
        }
        public int GetGenreID(string genreName)
        {
            int id = 0;
            var genre = _db.Genres.FirstOrDefault(g => g.GenreName == genreName);
            if(genre!=null)
                id=genre.Genre_ID;
            return id;
        }
        public int GetDirectorID(string directorName)
        {
            int id = 0;
            var director = _db.Directors.FirstOrDefault(d => d.DirectorName == directorName);
            if(director!=null)
                id= director.Director_ID;
            return id;
        }
        public int GetActorID(string actorName)
        {
            int id = 0;
            var actor = _db.Actors.FirstOrDefault(a => a.Name == actorName);
            if(actor!=null)
                id=actor.Actor_ID;
            return id;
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
                .Include(m => m.Genres)
                .Include(m => m.MovieActors)
                .ThenInclude(ma=>ma.Actor)
                .ToList();
        }

        public List<Movie> GetMovieByTitle(string Title)
        {
            return _db.Movies.Where(m => m.Title.Contains(Title))
                .Include(m => m.Director)             
                .Include(m => m.Genres)                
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
                existingMovie.Genres = updateMovie.Genres;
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
