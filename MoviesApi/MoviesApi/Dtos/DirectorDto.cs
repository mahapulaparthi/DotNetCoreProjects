using System.ComponentModel.DataAnnotations;

namespace MoviesApi.Dtos
{
    public class DirectorDto
    {
        [Required]
        public string DirectorName { get; set; }
    }
}
