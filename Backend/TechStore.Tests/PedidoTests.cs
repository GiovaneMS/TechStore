using TechStore.Estrutura.Entidades;
using TechStore.Estrutura.Enums;
using Xunit;

namespace TechStore.Tests
{
    public class PedidoTests
    {
        [Fact]
        public void Cancelar_PedidoJaPago_DeveLancarExcecao()
        {
            var pedido = new ComTab
            {
                ComStatus = PedidoStatus.Criado
            };
            
            pedido.Pagar(); 

            var exception = Assert.Throws<InvalidOperationException>(() => pedido.Cancelar());
            
            Assert.Equal("Pedidos pagos não podem ser cancelados.", exception.Message);
        }

        [Fact]
        public void Pagar_PedidoJaCancelado_DeveLancarExcecao()
        {
            var pedido = new ComTab
            {
                ComStatus = PedidoStatus.Criado
            };
            pedido.Cancelar(); 

            var exception = Assert.Throws<InvalidOperationException>(() => pedido.Pagar());
            Assert.Contains("não pode ser pago", exception.Message);
        }
    }
}
