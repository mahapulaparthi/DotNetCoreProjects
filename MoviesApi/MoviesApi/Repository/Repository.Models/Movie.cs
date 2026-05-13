using System.ComponentModel.DataAnnotations;

namespace MoviesApi.Repository.Repository.Models
{
    public class Movie
    {
        [Key]
        public int Movie_ID { get; set; }
        public string Movie_Code { get; set; }
        public string Title { get; set; }
        public List<Genre> Genres { get; set; }
        public int Director_ID { get; set; }
        public Director Director { get; set; }
        public string Duration { get; set; }
        public string ReleasedDate { get; set; }
        public double Rating { get; set; }
        public List<MovieActor> MovieActors { get; set; }
    }
}
