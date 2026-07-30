using FilmesGraphQL.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmesGraphQL.API.Data
{
    public class FilmesDbContext : DbContext
    {
        public DbSet<Filme> Filmes { get; set; } = null!;
        public DbSet<Avaliacao> Avaliacoes { get; set; } = null!;
        public FilmesDbContext(DbContextOptions<FilmesDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Filme>().Property(f => f.Genero).HasConversion<string>();
        }
    }
}
