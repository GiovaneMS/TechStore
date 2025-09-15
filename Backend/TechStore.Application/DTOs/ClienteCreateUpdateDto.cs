using System.ComponentModel.DataAnnotations;

namespace TechStore.Application.DTOs
{
 
    public class ClienteCreateUpdateDto
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 200 caracteres.")]
        public string Nome { get; set; } = null!;

        [Required(ErrorMessage = "O CPF é obrigatório.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "O CPF deve ter exatamente 11 caracteres.")]
        public string CPF { get; set; } = null!;

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "O e-mail fornecido não é válido.")]
        public string Email { get; set; } = null!;

        [StringLength(20, ErrorMessage = "O telefone não pode ter mais de 20 caracteres.")]
        public string? Telefone { get; set; }
    }
}
