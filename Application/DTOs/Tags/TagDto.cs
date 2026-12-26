using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Tags
{
    public class TagDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
    }
}
