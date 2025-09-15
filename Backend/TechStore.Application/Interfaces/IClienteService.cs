using System.Collections.Generic;
using System.Threading.Tasks;
using TechStore.Application.DTOs;

namespace TechStore.Application.Interfaces
{

    public interface IClienteService
    {

        Task<IEnumerable<ClienteDto>> GetAllAsync(string nome);

        Task<ClienteDto> GetByIdAsync(int id);


        Task<ClienteDto> CreateAsync(ClienteCreateUpdateDto clienteDto, int usuarioId);

        Task UpdateAsync(int id, ClienteCreateUpdateDto clienteDto, int usuarioId);

        Task DeleteAsync(int id);
    }
}
