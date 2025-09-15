
using System.ComponentModel.DataAnnotations;

namespace TechStore.Application.DTOs
{
    public class PedidoItemUpdateDto
    {
        [Required(ErrorMessage = "A quantidade é obrigatória.")]
        [Range(1, 100, ErrorMessage = "A quantidade de cada item deve ser no mínimo 1.")]
        public int Quantidade { get; set; }

        [Range(0, 1000000, ErrorMessage = "O desconto não pode ser um valor negativo.")]
        public decimal Desconto { get; set; }
    }
}
