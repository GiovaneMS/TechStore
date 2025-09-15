using System.ComponentModel.DataAnnotations;

namespace TechStore.Application.DTOs
{

    public class LoginRequestDto
    {
        [Required(ErrorMessage = "O campo Email é obrigatório.")]
        [EmailAddress(ErrorMessage = "O Email fornecido não é válido.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "O campo Senha é obrigatório.")]
        public string Senha { get; set; } = null!;
    }
}
