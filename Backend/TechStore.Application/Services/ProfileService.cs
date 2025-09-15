
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TechStore.Application.DTOs;
using TechStore.Application.Interfaces;
using TechStore.Application.Security;
using TechStore.DadosEfCore.Context;
using TechStore.Estrutura.Entidades;

namespace TechStore.Application.Services
{
    public class ProfileService : IProfileService
    {
        private readonly TechStoreDbContext _context;
        private readonly IPasswordService _passwordService;

        public ProfileService(TechStoreDbContext context, IPasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        public async Task<ProfileDto> GetProfileAsync(int userId)
        {
            var usuario = await _context.UsuTab.FindAsync(userId);
            var auth = await _context.AuthTab.FirstOrDefaultAsync(a => a.UsuId == userId);

            if (usuario == null || auth == null)
                throw new KeyNotFoundException("Perfil não encontrado.");

            return new ProfileDto
            {
                Id = usuario.UsuId,
                Nome = usuario.UsuNom,
                Email = auth.UsuEmail,
                Cpf = usuario.UsuCPF,
                DataNascimento = usuario.UsuDatNasc
            };
        }

        public async Task UpdateProfileAsync(int userId, ProfileUpdateDto profileUpdateDto)
        {
            var usuario = await _context.UsuTab.FindAsync(userId);

            if (usuario == null)
                throw new KeyNotFoundException("Perfil não encontrado.");

            usuario.UsuNom = profileUpdateDto.Nome;
            usuario.UsuDatNasc = profileUpdateDto.DataNascimento;
            
            usuario.RegrasNegocio(); 

            _context.UsuTab.Update(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto)
        {
            var auth = await _context.AuthTab.FirstOrDefaultAsync(a => a.UsuId == userId);

            if (auth == null)
                throw new KeyNotFoundException("Usuário não encontrado.");

            if (!_passwordService.VerifyPassword(auth.UsuSenha, changePasswordDto.OldPassword))
                throw new InvalidOperationException("A senha antiga está incorreta.");

            auth.UsuSenha = _passwordService.HashPassword(changePasswordDto.NewPassword);

            _context.AuthTab.Update(auth);
            await _context.SaveChangesAsync();
        }
    }
}
