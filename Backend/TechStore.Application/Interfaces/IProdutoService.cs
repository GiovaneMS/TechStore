using System.Collections.Generic;
using System.Threading.Tasks;
using TechStore.Application.DTOs;

namespace TechStore.Application.Interfaces
{
    public interface IProdutoService
    {
        Task<IEnumerable<ProdutoDto>> GetAllAsync(string descricao);

        Task<ProdutoDto> GetByIdAsync(int id);

        Task<ProdutoDto> CreateAsync(ProdutoCreateUpdateDto produtoDto, int usuarioId);

        Task UpdateAsync(int id, ProdutoCreateUpdateDto produtoDto, int usuarioId);

        Task DeleteAsync(int id);
    }
}
