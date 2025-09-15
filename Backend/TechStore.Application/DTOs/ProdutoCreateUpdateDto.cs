using System.ComponentModel.DataAnnotations;

namespace TechStore.Application.DTOs
{
    public class ProdutoCreateUpdateDto
    {
        [Required(ErrorMessage = "A descrição é obrigatória.")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "A descrição deve ter entre 5 e 500 caracteres.")]
        public string Descricao { get; set; } = null!;

        public string? DescricaoTecnica { get; set; }

        [Required(ErrorMessage = "O valor é obrigatório.")]
        [Range(0.01, 1000000.00, ErrorMessage = "O valor do produto deve ser positivo.")]
        public decimal Valor { get; set; }
    }
}
