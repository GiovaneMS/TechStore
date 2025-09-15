using System.Collections.Generic;

namespace TechStore.Application.DTOs
{

    public class PedidoDto
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNome { get; set; } = null!;
        public DateTime DataCadastro { get; set; }
        public DateTime? DataPagamento { get; set; }
        public DateTime? DataCancelamento { get; set; }
        public string Status { get; set; } = null!;
        public decimal ValorTotal { get; set; }
        public List<PedidoItemDto> Itens { get; set; }

        public PedidoDto()
        {
            Itens = new List<PedidoItemDto>();
        }
    }
}
