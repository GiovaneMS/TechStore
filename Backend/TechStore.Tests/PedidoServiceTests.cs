
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using TechStore.Application.DTOs;
using TechStore.Application.Services;
using TechStore.DadosEfCore.Context;
using TechStore.Estrutura.Entidades;
using Xunit;
using System.Linq;
using TechStore.Estrutura.Enums;
using System;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace TechStore.Tests
{
    public class PedidoServiceTests
    {
        private TechStoreDbContext GetInMemoryDbContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<TechStoreDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;
            var context = new TechStoreDbContext(options);
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
            return context;
        }

        private PesTab GetClienteValido(int id = 1)
        {
            return new PesTab { PesId = id, PesNom = "Cliente Teste", PesCPF = "11122233344", PesEmail = "teste@teste.com", CadUsuId = 1 };
        }

        private ProTab GetProdutoValido(int id = 1)
        {
            return new ProTab { ProId = id, ProDesc = "Produto Teste", ProVlr = 100, CadUsuId = 1 };
        }

        [Fact]
        public async Task CreateAsync_WithValidData_ShouldCreateAndReturnPedido()
        {
            var dbContext = GetInMemoryDbContext(nameof(CreateAsync_WithValidData_ShouldCreateAndReturnPedido));
            var cliente = GetClienteValido();
            var produto = GetProdutoValido();
            dbContext.PesTab.Add(cliente);
            dbContext.ProTab.Add(produto);
            await dbContext.SaveChangesAsync();

            var pedidoService = new PedidoService(dbContext);

            var pedidoDto = new PedidoCreateDto
            {
                ClienteId = 1,
                Itens = new List<PedidoItemCreateDto>
                {
                    new PedidoItemCreateDto { ProdutoId = 1, Quantidade = 2, Desconto = 10 }
                }
            };
            var usuarioId = 1;

            var result = await pedidoService.CreateAsync(pedidoDto, usuarioId);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal(1, dbContext.ComTab.Count());
            var pedidoNoBanco = await dbContext.ComTab.FirstAsync();
            Assert.Equal(190, pedidoNoBanco.ComVlr); 
        }

        [Fact]
        public async Task CreateAsync_WithNonExistentCliente_ShouldThrowKeyNotFoundException()
        {
            var dbContext = GetInMemoryDbContext(nameof(CreateAsync_WithNonExistentCliente_ShouldThrowKeyNotFoundException));
            var pedidoService = new PedidoService(dbContext);
            var pedidoDto = new PedidoCreateDto { ClienteId = 99, Itens = new List<PedidoItemCreateDto>() };

            var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() => 
                pedidoService.CreateAsync(pedidoDto, 1));
            Assert.Equal("Cliente não encontrado.", exception.Message);
        }

        [Fact]
        public async Task CreateAsync_WithNonExistentProduto_ShouldThrowKeyNotFoundException()
        {
            var dbContext = GetInMemoryDbContext(nameof(CreateAsync_WithNonExistentProduto_ShouldThrowKeyNotFoundException));
            var cliente = GetClienteValido();
            dbContext.PesTab.Add(cliente);
            await dbContext.SaveChangesAsync();

            var pedidoService = new PedidoService(dbContext);
            var pedidoDto = new PedidoCreateDto
            {
                ClienteId = 1,
                Itens = new List<PedidoItemCreateDto> { new PedidoItemCreateDto { ProdutoId = 99, Quantidade = 1 } }
            };

            var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() => 
                pedidoService.CreateAsync(pedidoDto, 1));
            Assert.Equal("Produto com ID 99 não encontrado.", exception.Message);
        }

        [Fact]
        public async Task PagarAsync_WithValidPedido_ShouldChangeStatusToPago()
        {
            var dbContext = GetInMemoryDbContext(nameof(PagarAsync_WithValidPedido_ShouldChangeStatusToPago));
            var pedido = new ComTab { ComId = 1, ComStatus = PedidoStatus.Criado, CadUsuId = 1, ComPesId = 1 };
            dbContext.ComTab.Add(pedido);
            await dbContext.SaveChangesAsync();
            var pedidoService = new PedidoService(dbContext);

            await pedidoService.PagarAsync(1, 1);

            var pedidoAtualizado = await dbContext.ComTab.FindAsync(1);
            Assert.Equal(PedidoStatus.Pago, pedidoAtualizado!.ComStatus);
            Assert.NotNull(pedidoAtualizado.ComDtaFin);
        }

        [Fact]
        public async Task CancelarAsync_PedidoJaPago_ShouldThrowInvalidOperationException()
        {
            var dbContext = GetInMemoryDbContext(nameof(CancelarAsync_PedidoJaPago_ShouldThrowInvalidOperationException));
            var pedido = new ComTab { ComId = 1, ComStatus = PedidoStatus.Pago, ComDtaFin = DateTime.UtcNow, CadUsuId = 1, ComPesId = 1 };
            dbContext.ComTab.Add(pedido);
            await dbContext.SaveChangesAsync();
            var pedidoService = new PedidoService(dbContext);

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => 
                pedidoService.CancelarAsync(1, 1));
            Assert.Equal("Pedidos pagos não podem ser cancelados.", exception.Message);
        }
    }
}
