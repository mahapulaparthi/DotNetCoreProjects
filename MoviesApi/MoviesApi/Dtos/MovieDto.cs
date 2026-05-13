using System.ComponentModel.DataAnnotations;

namespace MoviesApi.Dtos
{
    public class MovieDto
    {
        [Required]
        public string Title { get; set; }
        public List<ActorDto> Actors { get; set; }
        public DirectorDto Director { get; set; }
        public List<GenreDto> Genres { get; set; }
        [Required]
        public string Duration { get; set; }
        [Required]
        public string ReleasedDate { get; set; }
        [Required]
        public double Rating { get; set; }
    }
}
