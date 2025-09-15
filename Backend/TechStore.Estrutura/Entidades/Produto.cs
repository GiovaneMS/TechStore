namespace TechStore.Estrutura.Entidades
{
    public class ProTab
    {
        public int ProId { get; set; }
        public string ProDesc { get; set; } = null!;
        public string? ProDescTec { get; set; }
        public decimal ProVlr { get; set; }
        public DateTime ProDtaCad { get; set; }
        public DateTime? ProDtaEdi { get; set; }
        public int CadUsuId { get; set; }
        public int? EditUsuId { get; set; }

        public virtual UsuTab CadUsu { get; set; } = null!;
        public virtual UsuTab? EditUsu { get; set; }

        public ProTab()
        {
            ProDtaCad = DateTime.UtcNow;
        }

        public void RegrasNegocio()
        {
            if (string.IsNullOrWhiteSpace(ProDesc))
                throw new InvalidOperationException("A descrição do produto é obrigatória.");

            if (ProVlr <= 0)
                throw new InvalidOperationException("O valor do produto deve ser maior que zero.");
        }
    }
}
