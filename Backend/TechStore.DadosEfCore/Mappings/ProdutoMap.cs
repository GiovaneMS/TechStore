using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechStore.Estrutura.Entidades;

namespace TechStore.DadosEfCore.Mappings
{
    public class ProdutoMap : IEntityTypeConfiguration<ProTab>
    {
        public void Configure(EntityTypeBuilder<ProTab> builder)
        {
            builder.ToTable("ProTab");

            builder.HasKey(p => p.ProId);

            builder.Property(p => p.ProDesc)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(p => p.ProVlr)
                .IsRequired()
                .HasColumnType("decimal(18, 2)");

            builder.Property(p => p.ProDtaCad)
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
