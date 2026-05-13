using System.IO;

namespace MoviesManagementApp.Models
{
    public class MovieResponse
    {
        public string Title { get; set; }
        public List<Genre> Genres { get; set; }
        public Director Director { get; set; }
        public string Duration { get; set; }
        public double Rating { get; set; }
    }
}
