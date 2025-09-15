
using System.ComponentModel.DataAnnotations;

namespace TechStore.Application.DTOs
{
    public class ProfileUpdateDto
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Nome { get; set; } = null!;

        [Required]
        public DateTime DataNascimento { get; set; }
    }
}
