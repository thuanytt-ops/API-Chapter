using Chapter.WebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Chapter.WebApi.Contexts
{
    /// <summary>
    /// Contexto do Entity Framework mapeando as tabelas criadas pelo db.sql.
    /// </summary>
    public class ChapterContext : DbContext
    {
        public ChapterContext(DbContextOptions<ChapterContext> options) : base(options)
        {
        }

        public DbSet<Livro> Livros { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Livro>(entity =>
            {
                entity.ToTable("Livros");
                entity.HasKey(l => l.Id);
                entity.Property(l => l.Titulo).IsRequired().HasMaxLength(150).IsUnicode(false);
            });

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("Usuarios");
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(255).IsUnicode(false);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Senha).IsRequired().HasMaxLength(120).IsUnicode(false);
            });
        }
    }
}
