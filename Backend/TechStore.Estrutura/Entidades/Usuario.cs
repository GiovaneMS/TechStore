namespace TechStore.Estrutura.Entidades
{
    public class UsuTab
    {
        public int UsuId { get; set; }
        public string UsuNom { get; set; } = null!;
        public DateTime UsuDatNasc { get; set; }
        public string UsuCPF { get; set; } = null!;
        public DateTime UsuCad { get; set; }

        public virtual AuthTab Auth { get; set; } = null!;

        public UsuTab()
        {
            UsuCad = DateTime.UtcNow; 
        }

        public void RegrasNegocio()
        {
            if (string.IsNullOrWhiteSpace(UsuNom))
                throw new InvalidOperationException("O nome do usuário é obrigatório.");

            if (string.IsNullOrWhiteSpace(UsuCPF) || !CPFValido(UsuCPF))
                throw new InvalidOperationException("O CPF do usuário é inválido.");

            if (UsuDatNasc > DateTime.Now.AddYears(-18))
                throw new InvalidOperationException("O usuário deve ser maior de 18 anos.");
        }

        private bool CPFValido(string cpf)
        {
            return !string.IsNullOrWhiteSpace(cpf) && cpf.Length == 11 && cpf.All(char.IsDigit);
        }
    }
}
