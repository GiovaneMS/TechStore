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
    public class ClienteService : IClienteService
    {
        private readonly TechStoreDbContext _context;

        public ClienteService(TechStoreDbContext context)
        {
            _context = context;
        }

        public async Task<ClienteDto> CreateAsync(ClienteCreateUpdateDto clienteDto, int usuarioId)
        {
            if (await _context.PesTab.AnyAsync(p => p.PesCPF == clienteDto.CPF))
                throw new Exception("Já existe um cliente cadastrado com este CPF.");

            var pessoa = new PesTab
            {
                PesNom = clienteDto.Nome,
                PesCPF = clienteDto.CPF,
                PesEmail = clienteDto.Email,
                PesTel = clienteDto.Telefone,
                CadUsuId = usuarioId
            };
            pessoa.RegrasNegocio();

            _context.PesTab.Add(pessoa);
            await _context.SaveChangesAsync();

            return MapToDto(pessoa);
        }

        public async Task DeleteAsync(int id)
        {
            var pessoa = await _context.PesTab.FindAsync(id);
            if (pessoa == null)
                throw new KeyNotFoundException("Cliente não encontrado.");

            _context.PesTab.Remove(pessoa);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ClienteDto>> GetAllAsync(string nome)
        {
            var query = _context.PesTab.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(nome))
            {
                query = query.Where(p => p.PesNom.Contains(nome));
            }

            var pessoas = await query.ToListAsync();
            return pessoas.Select(MapToDto);
        }

        public async Task<ClienteDto> GetByIdAsync(int id)
        {
            var pessoa = await _context.PesTab.AsNoTracking().FirstOrDefaultAsync(p => p.PesId == id);
            if (pessoa == null)
                throw new KeyNotFoundException("Cliente não encontrado.");

            return MapToDto(pessoa);
        }

        public async Task UpdateAsync(int id, ClienteCreateUpdateDto clienteDto, int usuarioId)
        {
            var pessoa = await _context.PesTab.FindAsync(id);
            if (pessoa == null)
                throw new KeyNotFoundException("Cliente não encontrado.");

            if (await _context.PesTab.AnyAsync(p => p.PesCPF == clienteDto.CPF && p.PesId != id))
                throw new Exception("Já existe outro cliente cadastrado com este CPF.");

            pessoa.PesNom = clienteDto.Nome;
            pessoa.PesCPF = clienteDto.CPF;
            pessoa.PesEmail = clienteDto.Email;
            pessoa.PesTel = clienteDto.Telefone;
            pessoa.PesDtaEdi = DateTime.UtcNow;
            pessoa.EditUsuId = usuarioId;
            
            pessoa.RegrasNegocio();

            await _context.SaveChangesAsync();
        }

        private ClienteDto MapToDto(PesTab pessoa)
        {
            return new ClienteDto
            {
                Id = pessoa.PesId,
                Nome = pessoa.PesNom,
                CPF = pessoa.PesCPF,
                Email = pessoa.PesEmail,
                Telefone = pessoa.PesTel,
                DataCadastro = pessoa.PesDtaCad,
                DataEdicao = pessoa.PesDtaEdi,
                UsuarioCadastroId = pessoa.CadUsuId
            };
        }
    }
}
