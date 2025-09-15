
namespace TechStore.Application.DTOs
{
    public class ProfileDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Cpf { get; set; } = null!;
        public DateTime DataNascimento { get; set; }
    }
}
