using System.ComponentModel.DataAnnotations;

namespace MoviesApi.Repository.Repository.Models
{
    public class Genre
    {
        [Key]
        public int Genre_ID { get; set; }
        public string GenreName { get; set; }
        public List<Movie> Movies { get; set; }
    }
}
