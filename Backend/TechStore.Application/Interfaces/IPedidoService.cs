using System.Collections.Generic;
using System.Threading.Tasks;
using TechStore.Application.DTOs;
using TechStore.Estrutura.Enums;

namespace TechStore.Application.Interfaces
{
    public interface IPedidoService
    {
        Task<IEnumerable<PedidoDto>> GetAllAsync();

        Task<IEnumerable<PedidoDto>> GetByStatusAsync(PedidoStatus status);

        Task<PedidoDto> GetByIdAsync(int id);

        Task<PedidoDto> CreateAsync(PedidoCreateDto pedidoDto, int usuarioId);

        Task UpdateAsync(int id, PedidoUpdateDto pedidoDto, int usuarioId);

        Task PagarAsync(int id, int usuarioId);

        Task CancelarAsync(int id, int usuarioId);

        Task<IEnumerable<PedidoItemDto>> GetAllItemsAsync(int pedidoId);

        Task<PedidoItemDto> GetItemByIdAsync(int pedidoId, int itemId);

        Task<PedidoItemDto> AddItemAsync(int pedidoId, PedidoItemCreateDto itemDto, int usuarioId);

        Task UpdateItemAsync(int pedidoId, int itemId, PedidoItemUpdateDto itemDto, int usuarioId);

        Task RemoveItemAsync(int pedidoId, int itemId, int usuarioId);
    }
}
