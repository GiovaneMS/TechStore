using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechStore.Application.DTOs;
using TechStore.Application.Interfaces;
using TechStore.DadosEfCore.Context;
using TechStore.Estrutura.Entidades;

namespace TechStore.Application.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly TechStoreDbContext _context;

        public ProdutoService(TechStoreDbContext context)
        {
            _context = context;
        }

        public async Task<ProdutoDto> CreateAsync(ProdutoCreateUpdateDto produtoDto, int usuarioId)
        {
            var produto = new ProTab
            {
                ProDesc = produtoDto.Descricao,
                ProDescTec = produtoDto.DescricaoTecnica,
                ProVlr = produtoDto.Valor,
                CadUsuId = usuarioId
            };
            produto.RegrasNegocio();

            _context.ProTab.Add(produto);
            await _context.SaveChangesAsync();

            return MapToDto(produto);
        }

        public async Task DeleteAsync(int id)
        {
            var produto = await _context.ProTab.FindAsync(id);
            if (produto == null)
                throw new KeyNotFoundException("Produto não encontrado.");

            _context.ProTab.Remove(produto);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ProdutoDto>> GetAllAsync(string descricao)
        {
            var query = _context.ProTab.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(descricao))
            {
                query = query.Where(p => p.ProDesc.Contains(descricao));
            }

            var produtos = await query.ToListAsync();
            return produtos.Select(MapToDto);
        }

        public async Task<ProdutoDto> GetByIdAsync(int id)
        {
            var produto = await _context.ProTab.AsNoTracking().FirstOrDefaultAsync(p => p.ProId == id);
            if (produto == null)
                throw new KeyNotFoundException("Produto não encontrado.");

            return MapToDto(produto);
        }

        public async Task UpdateAsync(int id, ProdutoCreateUpdateDto produtoDto, int usuarioId)
        {
            var produto = await _context.ProTab.FindAsync(id);
            if (produto == null)
                throw new KeyNotFoundException("Produto não encontrado.");

            produto.ProDesc = produtoDto.Descricao;
            produto.ProDescTec = produtoDto.DescricaoTecnica;
            produto.ProVlr = produtoDto.Valor;
            produto.ProDtaEdi = DateTime.UtcNow;
            produto.EditUsuId = usuarioId;

            produto.RegrasNegocio();

            await _context.SaveChangesAsync();
        }

        private ProdutoDto MapToDto(ProTab produto)
        {
            return new ProdutoDto
            {
                Id = produto.ProId,
                Descricao = produto.ProDesc,
                DescricaoTecnica = produto.ProDescTec,
                Valor = produto.ProVlr,
                DataCadastro = produto.ProDtaCad,
                DataEdicao = produto.ProDtaEdi,
                UsuarioCadastroId = produto.CadUsuId
            };
        }
    }
}
