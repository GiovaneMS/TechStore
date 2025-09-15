namespace TechStore.Application.DTOs
{

    public class PedidoItemDto
    {
        public int Id { get; set; }
        public int ProdutoId { get; set; }
        public string ProdutoDescricao { get; set; } = null!; 
        public int Quantidade { get; set; }
        public decimal Desconto { get; set; }
        public decimal ValorUnitario { get; set; }  
        public decimal ValorTotalItem { get; set; } 
    }
}
