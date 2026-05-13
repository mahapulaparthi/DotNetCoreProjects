using System.ComponentModel.DataAnnotations;

namespace MoviesApi.Dtos
{
    public class GenreDto
    {
        [Required]
        public string GenreName { get; set; }
    }
}
