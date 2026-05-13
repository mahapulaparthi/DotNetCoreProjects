namespace MoviesApi.Exceptions
{
    public class InvalidUserDetailsException:Exception
    {
        public InvalidUserDetailsException(string message) : base(message) { }
    }
}
