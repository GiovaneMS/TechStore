
using System.ComponentModel.DataAnnotations;

namespace TechStore.Application.DTOs
{
    public class PedidoUpdateDto
    {
        [Required(ErrorMessage = "O ID do cliente é obrigatório.")]
        public int ClienteId { get; set; }
    }
}
