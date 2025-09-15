using Microsoft.EntityFrameworkCore;
using System.Reflection;
using TechStore.Estrutura.Entidades;

namespace TechStore.DadosEfCore.Context
{
    public class TechStoreDbContext : DbContext
    {
        public TechStoreDbContext(DbContextOptions<TechStoreDbContext> options) : base(options)
        { 
        }

        public DbSet<UsuTab> UsuTab { get; set; } = null!;
        public DbSet<AuthTab> AuthTab { get; set; } = null!;
        public DbSet<PesTab> PesTab { get; set; } = null!;
        public DbSet<ProTab> ProTab { get; set; } = null!;
        public DbSet<ComTab> ComTab { get; set; } = null!;
        public DbSet<ComIte> ComIte { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }
    }
}
