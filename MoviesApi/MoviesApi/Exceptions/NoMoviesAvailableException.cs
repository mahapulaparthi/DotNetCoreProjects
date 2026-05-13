namespace MoviesApi.Exceptions
{
    public class NoMoviesAvailableException:Exception
    {
        public NoMoviesAvailableException(string message) : base(message) { }
    }
}
