using System.ComponentModel.DataAnnotations;

namespace MoviesApi.Repository.Repository.Models
{
    public class Actor
    {
        [Key]
        public int Actor_ID { get; set; }
        public string Name { get; set; }
        public List<MovieActor> MovieActors { get; set; }
    }
}
