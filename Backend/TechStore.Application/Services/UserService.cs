
using Microsoft.EntityFrameworkCore;
using TechStore.Application.DTOs;
using TechStore.Application.Interfaces;
using TechStore.Application.Security;
using TechStore.DadosEfCore.Context;
using TechStore.Estrutura.Entidades;

namespace TechStore.Application.Services
{
    public class UserService : IUserService
    {
        private readonly TechStoreDbContext _context;
        private readonly IPasswordService _passwordService;

        public UserService(TechStoreDbContext context, IPasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync(string nomeOuEmail)
        {
            IQueryable<UsuTab> query = _context.UsuTab.AsQueryable();

            if (!string.IsNullOrWhiteSpace(nomeOuEmail))
            {
                query = query.Where(u => u.UsuNom.Contains(nomeOuEmail) || u.Auth.UsuEmail.Contains(nomeOuEmail));
            }

            var users = await query.OrderBy(u => u.UsuNom).ToListAsync();
            return users.Select(user => MapToDto(user));
        }

        public async Task<UserDto> GetByIdAsync(int id)
        {
            var user = await _context.UsuTab.AsNoTracking()
                                   .Include(u => u.Auth)
                                   .FirstOrDefaultAsync(u => u.UsuId == id);

            if (user == null) throw new KeyNotFoundException("Usuário não encontrado.");

            return MapToDto(user);
        }

        public async Task<UserDto> CreateAsync(UserCreateDto userDto, int creatingUserId)
        {
            if (await _context.AuthTab.AnyAsync(a => a.UsuEmail == userDto.Email))
                throw new InvalidOperationException("Já existe um usuário com este e-mail.");

            if (await _context.UsuTab.AnyAsync(u => u.UsuCPF == userDto.Cpf))
                throw new InvalidOperationException("Já existe um usuário com este CPF.");

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var newUser = new UsuTab
                {
                    UsuNom = userDto.Nome,
                    UsuCPF = userDto.Cpf,
                    UsuDatNasc = userDto.DataNascimento,
                    UsuCad = DateTime.UtcNow,
                };
                newUser.RegrasNegocio();
                _context.UsuTab.Add(newUser);
                await _context.SaveChangesAsync(); 

                var newAuth = new AuthTab
                {
                    UsuId = newUser.UsuId,
                    UsuEmail = userDto.Email,
                    UsuSenha = _passwordService.HashPassword(userDto.Password)
                };
                newAuth.RegrasNegocio();
                _context.AuthTab.Add(newAuth);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return MapToDto(newUser, newAuth);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task UpdateAsync(int id, UserUpdateDto userDto, int updatingUserId)
        {
            var user = await _context.UsuTab.Include(u => u.Auth).FirstOrDefaultAsync(u => u.UsuId == id);
            if (user == null) throw new KeyNotFoundException("Usuário não encontrado.");

            if (await _context.AuthTab.AnyAsync(a => a.UsuEmail == userDto.Email && a.UsuId != id))
                throw new InvalidOperationException("Já existe outro usuário com este e-mail.");

            if (await _context.UsuTab.AnyAsync(u => u.UsuCPF == userDto.Cpf && u.UsuId != id))
                throw new InvalidOperationException("Já existe outro usuário com este CPF.");

            user.UsuNom = userDto.Nome;
            user.UsuCPF = userDto.Cpf;
            user.UsuDatNasc = userDto.DataNascimento;
            user.RegrasNegocio();

            user.Auth!.UsuEmail = userDto.Email;
            user.Auth.RegrasNegocio();

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _context.UsuTab.Include(u => u.Auth).FirstOrDefaultAsync(u => u.UsuId == id);
            if (user == null) throw new KeyNotFoundException("Usuário não encontrado.");

            _context.AuthTab.Remove(user.Auth);
            _context.UsuTab.Remove(user);
            await _context.SaveChangesAsync();
        }

        private UserDto MapToDto(UsuTab user, AuthTab auth = null)
        {
            auth ??= user.Auth;
            return new UserDto
            {
                Id = user.UsuId,
                Nome = user.UsuNom,
                Email = auth?.UsuEmail ?? string.Empty,
                Cpf = user.UsuCPF,
                DataNascimento = user.UsuDatNasc,
                DataCadastro = user.UsuCad,
                UltimoLogin = auth?.UsuUltLogin
            };
        }
    }
}
