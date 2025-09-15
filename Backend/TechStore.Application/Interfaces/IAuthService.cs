using System.Threading.Tasks;
using TechStore.Application.DTOs;

namespace TechStore.Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
        Task RegistrarAsync(UsuarioRegistroDto request);
        Task<LoginResponseDto> RefreshTokenAsync(TokenRequestDto request);
        Task ForgotPasswordAsync(string email);
        Task ResetPasswordAsync(ResetPasswordDto request);
    }
}
