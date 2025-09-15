
using System.ComponentModel.DataAnnotations;

namespace TechStore.Application.DTOs
{
    public class UserCreateDto
    {
        [Required]
        public string Nome { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        public string Cpf { get; set; } = null!;

        [Required]
        public DateTime DataNascimento { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = null!;
    }
}
