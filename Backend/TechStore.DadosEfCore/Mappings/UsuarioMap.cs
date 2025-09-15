using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechStore.Estrutura.Entidades;

namespace TechStore.DadosEfCore.Mappings
{
    public class UsuarioMap : IEntityTypeConfiguration<UsuTab>
    {
        public void Configure(EntityTypeBuilder<UsuTab> builder)
        {
            builder.ToTable("UsuTab");

            builder.HasKey(u => u.UsuId);

            builder.Property(u => u.UsuNom)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(u => u.UsuDatNasc)
                .IsRequired();

            builder.Property(u => u.UsuCPF)
                .IsRequired()
                .HasMaxLength(11);

            builder.Property(u => u.UsuCad)
                .IsRequired();

            builder.HasOne(u => u.Auth)
                .WithOne(a => a.Usuario)
                .HasForeignKey<AuthTab>(a => a.UsuId); 
        }
    }
}
