using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using TechStore.Estrutura.Entidades;

namespace TechStore.Application.Security
{
    public interface ITokenService
    {
        JwtSecurityToken GenerateAccessToken(UsuTab usuario, AuthTab auth);
        string GenerateRefreshToken();
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }
}
