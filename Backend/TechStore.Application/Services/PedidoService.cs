using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechStore.Application.DTOs;
using TechStore.Application.Interfaces;
using TechStore.DadosEfCore.Context;
using TechStore.Estrutura.Entidades;
using TechStore.Estrutura.Enums;

namespace TechStore.Application.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly TechStoreDbContext _context;

        public PedidoService(TechStoreDbContext context)
        {
            _context = context;
        }

        public async Task<PedidoDto> CreateAsync(PedidoCreateDto pedidoDto, int usuarioId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (!await _context.PesTab.AnyAsync(p => p.PesId == pedidoDto.ClienteId))
                    throw new KeyNotFoundException("Cliente não encontrado.");

                var pedido = new ComTab
                {
                    ComPesId = pedidoDto.ClienteId,
                    CadUsuId = usuarioId
                };

                var produtoIds = pedidoDto.Itens.Select(i => i.ProdutoId).Distinct().ToList();
                var produtosDoBanco = await _context.ProTab
                    .Where(p => produtoIds.Contains(p.ProId))
                    .ToDictionaryAsync(p => p.ProId);

                foreach (var itemDto in pedidoDto.Itens)
                {
                    if (!produtosDoBanco.TryGetValue(itemDto.ProdutoId, out var produto))
                        throw new KeyNotFoundException($"Produto com ID {itemDto.ProdutoId} não encontrado.");

                    var pedidoItem = new ComIte
                    {
                        Produto = produto,
                        ProId = produto.ProId,
                        ComIteQtd = itemDto.Quantidade,
                        ComItedesc = itemDto.Desconto,
                        CadUsuId = usuarioId
                    };
                    pedidoItem.RegrasNegocio();
                    pedido.Itens.Add(pedidoItem);
                }

                pedido.RegrasNegocio(); 

                _context.ComTab.Add(pedido);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return await GetByIdAsync(pedido.ComId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task UpdateAsync(int id, PedidoUpdateDto pedidoDto, int usuarioId)
        {
            var pedido = await _context.ComTab.FindAsync(id);
            if (pedido == null)
                throw new KeyNotFoundException("Pedido não encontrado.");

            if (pedido.ComStatus != PedidoStatus.Criado)
                throw new InvalidOperationException("Apenas pedidos com status 'Criado' podem ser editados.");

            if (!await _context.PesTab.AnyAsync(p => p.PesId == pedidoDto.ClienteId))
                throw new KeyNotFoundException("Cliente não encontrado.");

            pedido.ComPesId = pedidoDto.ClienteId;
            pedido.EditUsuId = usuarioId;
            pedido.ComDtaEdit = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<PedidoDto>> GetAllAsync()
        {
            var pedidos = await _context.ComTab
                .AsNoTracking()
                .Include(p => p.Cliente)
                .OrderByDescending(p => p.ComDtaCad)
                .ToListAsync();
            
            return pedidos.Select(p => MapToDto(p, false)); 
        }

        public async Task<IEnumerable<PedidoDto>> GetByStatusAsync(PedidoStatus status)
        {
            var pedidos = await _context.ComTab
                .AsNoTracking()
                .Where(p => p.ComStatus == status)
                .Include(p => p.Cliente)
                .OrderByDescending(p => p.ComDtaCad)
                .ToListAsync();

            return pedidos.Select(p => MapToDto(p, false));
        }

        public async Task<PedidoDto> GetByIdAsync(int id)
        {
            var pedido = await _context.ComTab
                .AsNoTracking()
                .Include(p => p.Cliente)
                .Include(p => p.Itens)
                    .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(p => p.ComId == id);

            if (pedido == null)
                throw new KeyNotFoundException("Pedido não encontrado.");

            return MapToDto(pedido, true); 
        }

        public async Task PagarAsync(int id, int usuarioId)
        {
            var pedido = await _context.ComTab.FindAsync(id);
            if (pedido == null)
                throw new KeyNotFoundException("Pedido não encontrado.");

            pedido.Pagar();
            pedido.EditUsuId = usuarioId;
            pedido.ComDtaEdit = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        public async Task CancelarAsync(int id, int usuarioId)
        {
            var pedido = await _context.ComTab.FindAsync(id);
            if (pedido == null)
                throw new KeyNotFoundException("Pedido não encontrado.");

            pedido.Cancelar();
            pedido.EditUsuId = usuarioId;
            pedido.ComDtaEdit = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        private PedidoDto MapToDto(ComTab pedido, bool includeItens)
        {
            var dto = new PedidoDto
            {
                Id = pedido.ComId,
                ClienteId = pedido.ComPesId,
                ClienteNome = pedido.Cliente?.PesNom,
                DataCadastro = pedido.ComDtaCad,
                DataPagamento = pedido.ComDtaFin,
                DataCancelamento = pedido.ComDtaCan,
                Status = pedido.ComStatus.ToString(),
                ValorTotal = pedido.ComVlr
            };

            if (includeItens)
            {
                dto.Itens = pedido.Itens?.Select(item => new PedidoItemDto
                {
                    Id = item.ComIteId,
                    ProdutoId = item.ProId,
                    ProdutoDescricao = item.Produto?.ProDesc ?? string.Empty,
                    Quantidade = item.ComIteQtd,
                    Desconto = item.ComItedesc,
                    ValorUnitario = item.Produto?.ProVlr ?? 0,
                    ValorTotalItem = (item.ComIteQtd * (item.Produto?.ProVlr ?? 0)) - item.ComItedesc
                }).ToList() ?? new List<PedidoItemDto>();
            }

            return dto;
        }


        public async Task<IEnumerable<PedidoItemDto>> GetAllItemsAsync(int pedidoId)
        {
            var pedido = await _context.ComTab
                .AsNoTracking()
                .Include(p => p.Itens).ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(p => p.ComId == pedidoId);

            if (pedido == null) throw new KeyNotFoundException("Pedido não encontrado.");

            return pedido.Itens.Select(item => MapItemToDto(item));
        }

        public async Task<PedidoItemDto> GetItemByIdAsync(int pedidoId, int itemId)
        {
            var item = await _context.ComIte
                .AsNoTracking()
                .Include(i => i.Produto)
                .FirstOrDefaultAsync(i => i.ComId == pedidoId && i.ComIteId == itemId);

            if (item == null) throw new KeyNotFoundException("Item do pedido não encontrado.");

            return MapItemToDto(item);
        }

        public async Task<PedidoItemDto> AddItemAsync(int pedidoId, PedidoItemCreateDto itemDto, int usuarioId)
        {
            var pedido = await FindPedidoForModification(pedidoId);

            var produto = await _context.ProTab.FindAsync(itemDto.ProdutoId);
            if (produto == null) throw new KeyNotFoundException($"Produto com ID {itemDto.ProdutoId} não encontrado.");

            var novoItem = new ComIte
            {
                Produto = produto,
                ProId = produto.ProId,
                ComIteQtd = itemDto.Quantidade,
                ComItedesc = itemDto.Desconto,
                CadUsuId = usuarioId
            };
            novoItem.RegrasNegocio();

            pedido.Itens.Add(novoItem);
            pedido.RegrasNegocio(); 

            await _context.SaveChangesAsync();
            return MapItemToDto(novoItem);
        }

        public async Task UpdateItemAsync(int pedidoId, int itemId, PedidoItemUpdateDto itemDto, int usuarioId)
        {
            var pedido = await FindPedidoForModification(pedidoId);
            var item = pedido.Itens.FirstOrDefault(i => i.ComIteId == itemId);
            if (item == null) throw new KeyNotFoundException("Item do pedido não encontrado.");

            item.ComIteQtd = itemDto.Quantidade;
            item.ComItedesc = itemDto.Desconto;
            item.EditUsuId = usuarioId;
            item.ComIteDtaEdi = DateTime.UtcNow;
            item.RegrasNegocio();

            pedido.RegrasNegocio(); 
            await _context.SaveChangesAsync();
        }

        public async Task RemoveItemAsync(int pedidoId, int itemId, int usuarioId)
        {
            var pedido = await FindPedidoForModification(pedidoId);
            var item = pedido.Itens.FirstOrDefault(i => i.ComIteId == itemId);
            if (item == null) throw new KeyNotFoundException("Item do pedido não encontrado.");

            _context.ComIte.Remove(item);
            
            pedido.Itens.Remove(item);
            pedido.RegrasNegocio(); 

            await _context.SaveChangesAsync();
        }

        private async Task<ComTab> FindPedidoForModification(int pedidoId)
        {
            var pedido = await _context.ComTab
                .Include(p => p.Itens).ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(p => p.ComId == pedidoId);

            if (pedido == null) throw new KeyNotFoundException("Pedido não encontrado.");
            if (pedido.ComStatus != PedidoStatus.Criado) throw new InvalidOperationException("Apenas pedidos com status 'Criado' podem ser modificados.");

            return pedido;
        }

        private PedidoItemDto MapItemToDto(ComIte item)
        {
            return new PedidoItemDto
            {
                Id = item.ComIteId,
                ProdutoId = item.ProId,
                ProdutoDescricao = item.Produto?.ProDesc ?? string.Empty,
                Quantidade = item.ComIteQtd,
                Desconto = item.ComItedesc,
                ValorUnitario = item.Produto?.ProVlr ?? 0,
                ValorTotalItem = (item.ComIteQtd * (item.Produto?.ProVlr ?? 0)) - item.ComItedesc
            };
        }
    }
}
