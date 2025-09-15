using TechStore.Estrutura.Enums;
using System.Collections.Generic;
using System.Linq;

namespace TechStore.Estrutura.Entidades
{
    public class ComTab
    {
        public int ComId { get; set; }
        public int ComPesId { get; set; } 
        public DateTime ComDtaCad { get; set; }
        public DateTime? ComDtaEdit { get; set; }
        public PedidoStatus ComStatus { get; set; }
        public decimal ComVlr { get; set; }
        public DateTime? ComDtaFin { get; set; } 
        public DateTime? ComDtaCan { get; set; } 
        public int CadUsuId { get; set; }
        public int? EditUsuId { get; set; }

        public virtual PesTab Cliente { get; set; } = null!;
        public virtual UsuTab CadUsu { get; set; } = null!;
        public virtual UsuTab? EditUsu { get; set; }
        public virtual ICollection<ComIte> Itens { get; set; }

        public ComTab()
        {
            ComDtaCad = DateTime.UtcNow;
            ComStatus = PedidoStatus.Criado;
            Itens = new List<ComIte>();
        }

        public void CalcularValorTotal()
        {
            ComVlr = Itens.Sum(item => (item.ComIteQtd * item.Produto.ProVlr) - item.ComItedesc);
        }

        public void Pagar()
        {
            if (ComStatus != PedidoStatus.Criado)
                throw new InvalidOperationException("Este pedido não pode ser pago, pois seu status atual é '" + ComStatus + "'.");

            ComStatus = PedidoStatus.Pago;
            ComDtaFin = DateTime.UtcNow;
        }

        public void Cancelar()
        {
            if (ComStatus == PedidoStatus.Pago)
                throw new InvalidOperationException("Pedidos pagos não podem ser cancelados.");

            if (ComStatus == PedidoStatus.Cancelado)
                return; 

            ComStatus = PedidoStatus.Cancelado;
            ComDtaCan = DateTime.UtcNow;
        }

        public void RegrasNegocio()
        {
            if (ComPesId <= 0)
                throw new InvalidOperationException("Um cliente deve ser associado ao pedido.");

            if (!Itens.Any())
                throw new InvalidOperationException("O pedido deve conter pelo menos um item.");
            
            CalcularValorTotal();

            if (ComVlr < 0)
                throw new InvalidOperationException("O valor total do pedido não pode ser negativo.");
        }
    }
}
