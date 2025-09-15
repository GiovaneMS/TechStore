using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TechStore.Application.DTOs
{

    public class PedidoItemCreateDto
    {
        [Required(ErrorMessage = "O ID do produto é obrigatório.")]
        public int ProdutoId { get; set; }

        [Required(ErrorMessage = "A quantidade é obrigatória.")]
        [Range(1, 100, ErrorMessage = "A quantidade de cada item deve ser no mínimo 1.")]
        public int Quantidade { get; set; }

        [Range(0, 1000000, ErrorMessage = "O desconto não pode ser um valor negativo.")]
        public decimal Desconto { get; set; } = 0;
    }

    public class PedidoCreateDto
    {
        [Required(ErrorMessage = "O ID do cliente é obrigatório.")]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "A lista de itens é obrigatória.")]
        [MinLength(1, ErrorMessage = "O pedido deve conter pelo menos um item.")]
        public List<PedidoItemCreateDto> Itens { get; set; } = new List<PedidoItemCreateDto>();
    }
}
