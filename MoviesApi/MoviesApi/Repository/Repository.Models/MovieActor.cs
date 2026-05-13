namespace MoviesApi.Repository.Repository.Models
{
    public class MovieActor
    {
        public int Movie_ID { get; set; }
        public Movie Movie { get; set; }
        public int Actor_ID { get; set; }
        public Actor Actor { get; set; }
        public string RoleType { get; set; }
    }
}
