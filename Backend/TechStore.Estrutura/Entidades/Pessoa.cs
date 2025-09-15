namespace TechStore.Estrutura.Entidades
{
    public class PesTab
    {
        public int PesId { get; set; }
        public string PesNom { get; set; } = null!;
        public string PesCPF { get; set; } = null!;
        public string PesEmail { get; set; } = null!;
        public string? PesTel { get; set; }
        public DateTime PesDtaCad { get; set; }
        public DateTime? PesDtaEdi { get; set; }
        public int CadUsuId { get; set; }
        public int? EditUsuId { get; set; }

        public virtual UsuTab CadUsu { get; set; } = null!;
        public virtual UsuTab? EditUsu { get; set; }

        public PesTab()
        {
            PesDtaCad = DateTime.UtcNow;
        }

        public void RegrasNegocio()
        {
            if (string.IsNullOrWhiteSpace(PesNom))
                throw new InvalidOperationException("O nome do cliente é obrigatório.");

            if (string.IsNullOrWhiteSpace(PesCPF) || !CPFValido(PesCPF))
                throw new InvalidOperationException("O CPF do cliente é inválido.");

            if (string.IsNullOrWhiteSpace(PesEmail) || !PesEmail.Contains("@"))
                throw new InvalidOperationException("O e-mail de contato do cliente é inválido.");
        }

        private bool CPFValido(string cpf)
        {
            return !string.IsNullOrWhiteSpace(cpf) && cpf.Length == 11 && cpf.All(char.IsDigit);
        }
    }
}
