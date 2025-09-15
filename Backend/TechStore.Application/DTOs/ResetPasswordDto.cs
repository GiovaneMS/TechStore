namespace TechStore.Application.DTOs
{
    public class ResetPasswordDto
    {
        public string Email { get; set; } = null!;
        public string Token { get; set; } = null!;
        public string NovaSenha { get; set; } = null!;
    }
}
