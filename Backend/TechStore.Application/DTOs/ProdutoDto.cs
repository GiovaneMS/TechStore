namespace TechStore.Application.DTOs
{
    public class ProdutoDto
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = null!;
        public string? DescricaoTecnica { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataEdicao { get; set; }
        public int UsuarioCadastroId { get; set; }
    }
}
