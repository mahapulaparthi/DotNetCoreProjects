namespace MoviesApi.Dtos
{
    public class MovieResponse
    {
        public string Movie_Code { get; set; }
        public string Title { get; set; }
        public List<ActorDto> Actors { get; set; }
        public DirectorDto Director { get; set; }
        public List<GenreDto> Genres { get; set; }
        public string Duration { get; set; }
        public string ReleasedDate { get; set; }
        public double Rating { get; set; }
    }
}
