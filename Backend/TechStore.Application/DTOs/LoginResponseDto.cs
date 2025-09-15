namespace TechStore.Application.DTOs
{

    public class LoginResponseDto
    {
        public string Token { get; set; } = null!;
        public DateTime Expiration { get; set; }
        public string RefreshToken { get; set; } = null!;
        public DateTime RefreshTokenExpiration { get; set; }
        public string UsuarioNome { get; set; } = null!;
        public string UsuarioEmail { get; set; } = null!;
    }
}
