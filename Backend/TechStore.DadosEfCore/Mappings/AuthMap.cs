using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechStore.Estrutura.Entidades;

namespace TechStore.DadosEfCore.Mappings
{
    public class AuthMap : IEntityTypeConfiguration<AuthTab>
    {
        public void Configure(EntityTypeBuilder<AuthTab> builder)
        {
            builder.ToTable("AuthTab");

            builder.HasKey(a => a.AuthId);

            builder.Property(a => a.UsuEmail)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(a => a.UsuSenha)
                .IsRequired();

            builder.Property(a => a.RefreshToken)
                .IsRequired(false);

            builder.Property(a => a.RefreshTokenExpiryTime)
                .IsRequired(false); 
            builder.Property(a => a.PasswordResetToken)
                .IsRequired(false); 

            builder.Property(a => a.ResetTokenExpiry)
                .IsRequired(false); 

            builder.HasIndex(a => a.UsuId).IsUnique();
            builder.HasIndex(a => a.UsuEmail).IsUnique();

        }
    }
}
