namespace TechStore.Estrutura.Entidades
{
    public class ComIte
    {
        public int ComIteId { get; set; }
        public int ComId { get; set; }
        public int ProId { get; set; }
        public int ComIteQtd { get; set; }
        public decimal ComItedesc { get; set; } 
        public DateTime ComIteDtaCad { get; set; }
        public DateTime? ComIteDtaEdi { get; set; }
        public int CadUsuId { get; set; }
        public int? EditUsuId { get; set; }

        public virtual ComTab Pedido { get; set; } = null!;
        public virtual ProTab Produto { get; set; } = null!;
        public virtual UsuTab CadUsu { get; set; } = null!;
        public virtual UsuTab? EditUsu { get; set; }

        public ComIte()
        {
            ComIteDtaCad = DateTime.UtcNow;
        }

        public void RegrasNegocio()
        {
            if (ProId <= 0)
                throw new InvalidOperationException("Um produto deve ser informado no item do pedido.");

            if (ComIteQtd <= 0)
                throw new InvalidOperationException("A quantidade do item deve ser maior que zero.");

            if (ComItedesc < 0)
                throw new InvalidOperationException("O desconto do item não pode ser negativo.");
        }
    }
}
