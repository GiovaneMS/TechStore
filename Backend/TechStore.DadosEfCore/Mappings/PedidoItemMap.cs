using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechStore.Estrutura.Entidades;

namespace TechStore.DadosEfCore.Mappings
{
    public class PedidoItemMap : IEntityTypeConfiguration<ComIte>
    {
        public void Configure(EntityTypeBuilder<ComIte> builder)
        {
            builder.ToTable("ComIte");

            builder.HasKey(i => i.ComIteId);

            builder.Property(i => i.ComIteQtd)
                .IsRequired();

            builder.Property(i => i.ComItedesc)
                .IsRequired()
                .HasColumnName("ComIteDesc") 
                .HasColumnType("decimal(18, 2)");

            builder.HasOne(i => i.Produto)
                .WithMany() 
                .HasForeignKey(i => i.ProId)
                .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(i => i.CadUsu)
                .WithMany()
                .HasForeignKey(i => i.CadUsuId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.EditUsu)
                .WithMany()
                .HasForeignKey(i => i.EditUsuId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
