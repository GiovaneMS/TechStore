using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechStore.Estrutura.Entidades;

namespace TechStore.DadosEfCore.Mappings
{
    public class PedidoMap : IEntityTypeConfiguration<ComTab>
    {
        public void Configure(EntityTypeBuilder<ComTab> builder)
        {
            builder.ToTable("ComTab");

            builder.HasKey(c => c.ComId);

            builder.Property(c => c.ComVlr)
                .IsRequired()
                .HasColumnType("decimal(18, 2)");

            builder.Property(c => c.ComStatus)
                .IsRequired();

            builder.HasOne(c => c.Cliente)
                .WithMany() 
                .HasForeignKey(c => c.ComPesId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.CadUsu)
                .WithMany()
                .HasForeignKey(c => c.CadUsuId)
                .OnDelete(DeleteBehavior.Restrict);

            
            builder.HasOne(c => c.EditUsu)
                .WithMany()
                .HasForeignKey(c => c.EditUsuId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(c => c.Itens)
                .WithOne(i => i.Pedido)
                .HasForeignKey(i => i.ComId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
