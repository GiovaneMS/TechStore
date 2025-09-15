using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechStore.Estrutura.Entidades;

namespace TechStore.DadosEfCore.Mappings
{
    public class PessoaMap : IEntityTypeConfiguration<PesTab>
    {
        public void Configure(EntityTypeBuilder<PesTab> builder)
        {
            builder.ToTable("PesTab");

            builder.HasKey(p => p.PesId);

            builder.Property(p => p.PesNom)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.PesCPF)
                .IsRequired()
                .HasMaxLength(11);
            
            builder.HasIndex(p => p.PesCPF).IsUnique();

            builder.Property(p => p.PesEmail)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(p => p.PesTel)
                .HasMaxLength(20);

            builder.Property(p => p.PesDtaCad)
                .IsRequired();

            builder.HasOne(p => p.CadUsu)
                .WithMany() 
                .HasForeignKey(p => p.CadUsuId)
                .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(p => p.EditUsu)
                .WithMany() 
                .HasForeignKey(p => p.EditUsuId)
                .OnDelete(DeleteBehavior.NoAction); 
        }
    }
}
