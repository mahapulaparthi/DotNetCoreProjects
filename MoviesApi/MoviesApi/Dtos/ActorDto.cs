using System.ComponentModel.DataAnnotations;

namespace MoviesApi.Dtos
{
    public class ActorDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string RoleType { get; set; }
    }
}
