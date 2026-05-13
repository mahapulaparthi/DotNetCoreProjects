using System.ComponentModel.DataAnnotations;

namespace MoviesApi.Repository.Repository.Models
{
    public class Director
    {
        [Key]
        public int Director_ID { get; set; }
        public string DirectorName { get; set; }
        public List<Movie> Movies { get; set; }
    }
}
