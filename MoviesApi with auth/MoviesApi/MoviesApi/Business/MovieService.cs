using AutoMapper;
using MoviesApi.Dtos;
using MoviesApi.Repository.Repository.Models;
using MoviesApi.Repository.Repository.Services;

namespace MoviesApi.Business
{
    public class MovieService : IMovieService
    {
        private readonly IMapper _mapper;
        private readonly IMovieRepository _movieRepository;
        public MovieService(IMapper mapper,IMovieRepository movieRepository)
        {
            _mapper = mapper;
            _movieRepository = movieRepository;
        }

        public bool AddMovie(MovieDto movieDto)
        {
            bool status = false;
            Movie movie=_mapper.Map<Movie>(movieDto);
            movie.Movie_Code= CreateMovieCode(movieDto.Title, movieDto.ReleasedDate);
            movie.Genre.GenreName =movie.Genre.GenreName;
            status=_movieRepository.AddMovie(movie);
            return status;
        }

        public List<MovieResponse> GetAllMovies()
        {
            List<Movie> Movies = null;
            List<MovieResponse> responses = new List<MovieResponse>();
            Movies =_movieRepository.GetAllMovies();
            if (Movies != null)
            {
                foreach (Movie movie in Movies)
                {
                    MovieResponse response = _mapper.Map<MovieResponse>(movie);
                    responses.Add(response);
                }
            }
            return responses;
        }

        public List<MovieResponse> GetMovieByTitle(string Title)
        {
            List<MovieResponse> responses = new List<MovieResponse>();
            List<Movie> Movies = _movieRepository.GetMovieByTitle(Title);
            foreach (Movie movie in Movies)
            {
                MovieResponse response = _mapper.Map<MovieResponse>(movie);
                responses.Add(response);
            }
            return responses;

        }

        public bool UpdateMovie(string MovieCode, MovieResponse updateDto)
        {
            Movie update = _mapper.Map<Movie>(updateDto);
            bool status = _movieRepository.UpdateMovieDetails(MovieCode, update);
            return status;
        }

        protected string CreateMovieCode(string Title,string ReleasedDate)
        {
            string MovieCode = Title + "-" + ReleasedDate;
            return MovieCode;
        }
        //protected string NormalizeGenreString(string genreName)
        //{
        //    return string.Join(", ", genreName
        //        .Split(',')
        //        .Select(g => g.Trim())
        //        .OrderBy(g => g)
        //    );
        //}
    }
}
