using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Threading.Tasks;
using TechStore.Application.DTOs;
using TechStore.Application.Interfaces;
using TechStore.Application.Security;
using TechStore.DadosEfCore.Context;
using TechStore.Estrutura.Entidades;

namespace TechStore.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly TechStoreDbContext _context;
        private readonly IPasswordService _passwordService;
        private readonly ITokenService _tokenService;

        public AuthService(TechStoreDbContext context, IPasswordService passwordService, ITokenService tokenService)
        {
            _context = context;
            _passwordService = passwordService;
            _tokenService = tokenService;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
        {
            var auth = await _context.AuthTab
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(a => a.UsuEmail == request.Email);

            if (auth == null || !_passwordService.VerifyPassword(auth.UsuSenha, request.Senha))
                throw new Exception("Usuário ou senha inválidos.");

            var accessToken = _tokenService.GenerateAccessToken(auth.Usuario, auth);
            var refreshToken = _tokenService.GenerateRefreshToken();

            auth.RefreshToken = refreshToken;
            auth.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7); 
            auth.UsuUltLogin = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();

            return new LoginResponseDto
            {
                Token = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().WriteToken(accessToken),
                Expiration = accessToken.ValidTo,
                RefreshToken = refreshToken,
                RefreshTokenExpiration = auth.RefreshTokenExpiryTime!.Value,
                UsuarioNome = auth.Usuario.UsuNom,
                UsuarioEmail = auth.UsuEmail
            };
        }

        public async Task RegistrarAsync(UsuarioRegistroDto request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (await _context.AuthTab.AnyAsync(a => a.UsuEmail == request.Email))
                    throw new Exception("Este e-mail já está em uso.");
                if (await _context.UsuTab.AnyAsync(u => u.UsuCPF == request.CPF))
                    throw new Exception("Este CPF já está em uso.");

                var usuario = new UsuTab
                {
                    UsuNom = request.Nome,
                    UsuDatNasc = request.DataNascimento,
                    UsuCPF = request.CPF
                };
                usuario.RegrasNegocio(); 

                var auth = new AuthTab
                {
                    UsuEmail = request.Email,
                    UsuSenha = _passwordService.HashPassword(request.Senha),
                    Usuario = usuario 
                };
                auth.RegrasNegocio(); 

                _context.AuthTab.Add(auth);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw; 
            }
        }

        public async Task<LoginResponseDto> RefreshTokenAsync(TokenRequestDto request)
        {
            var principal = _tokenService.GetPrincipalFromExpiredToken(request.AccessToken);
            var userEmail = principal?.Identity?.Name ?? throw new SecurityTokenException("Invalid token: User email not found."); 

            var auth = await _context.AuthTab
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(a => a.UsuEmail == userEmail);

            if (auth == null || auth.RefreshToken != request.RefreshToken || auth.RefreshTokenExpiryTime <= DateTime.UtcNow)
                throw new SecurityTokenException("Invalid client request");

            var newAccessToken = _tokenService.GenerateAccessToken(auth.Usuario, auth);
            var newRefreshToken = _tokenService.GenerateRefreshToken();

            auth.RefreshToken = newRefreshToken;
            await _context.SaveChangesAsync();

            return new LoginResponseDto
            {
                Token = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().WriteToken(newAccessToken),
                Expiration = newAccessToken.ValidTo,
                RefreshToken = newRefreshToken,
                RefreshTokenExpiration = auth.RefreshTokenExpiryTime!.Value,
                UsuarioNome = auth.Usuario.UsuNom,
                UsuarioEmail = auth.UsuEmail
            };
        }

        public async Task ForgotPasswordAsync(string email)
        {
            var auth = await _context.AuthTab.FirstOrDefaultAsync(a => a.UsuEmail == email);
            if (auth == null)
            {
                
                return;
            }

            auth.PasswordResetToken = _tokenService.GenerateRefreshToken(); 
            auth.ResetTokenExpiry = DateTime.UtcNow.AddHours(1); 

            await _context.SaveChangesAsync();

        }

        public async Task ResetPasswordAsync(ResetPasswordDto request)
        {
            var auth = await _context.AuthTab.FirstOrDefaultAsync(a => a.UsuEmail == request.Email);

            if (auth == null || auth.PasswordResetToken != request.Token || auth.ResetTokenExpiry <= DateTime.UtcNow)
            {
                throw new Exception("Invalid token or email.");
            }

            auth.UsuSenha = _passwordService.HashPassword(request.NovaSenha);
            auth.PasswordResetToken = null;
            auth.ResetTokenExpiry = null;

            await _context.SaveChangesAsync();
        }
    }
}
