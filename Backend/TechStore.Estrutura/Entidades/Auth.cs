namespace TechStore.Estrutura.Entidades
{
    public class AuthTab
    {
        public int AuthId { get; set; }
        public int UsuId { get; set; }
        public string UsuEmail { get; set; } = null!;
        public string UsuSenha { get; set; } = null!; 
        public DateTime? UsuUltLogin { get; set; }

        public string RefreshToken { get; set; } = null!;
        public DateTime? RefreshTokenExpiryTime { get; set; }

        public string? PasswordResetToken { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }


        public virtual UsuTab Usuario { get; set; } = null!;

        public void RegrasNegocio()
        {
            if (string.IsNullOrWhiteSpace(UsuEmail) || !UsuEmail.Contains("@"))
                throw new InvalidOperationException("O e-mail fornecido é inválido.");
            
            if (string.IsNullOrWhiteSpace(UsuSenha))
                throw new InvalidOperationException("A senha é obrigatória.");
        }
    }
}
