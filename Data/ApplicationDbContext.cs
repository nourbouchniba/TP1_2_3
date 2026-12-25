
using Microsoft.EntityFrameworkCore;
using TP2.Models;
using System.Text.Json;

namespace TP2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Genre> Genres => Set<Genre>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Chemin vers le fichier JSON
            var path = Path.Combine(
                AppContext.BaseDirectory,
                "Data",
                "Seed",
                "genres.json"
            );

            // Lire et convertir le JSON en liste de genres
            var genres = JsonSerializer.Deserialize<List<Genre>>(
                File.ReadAllText(path),
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            ) ?? new List<Genre>();

            // Ajouter les genres comme données initiales
            modelBuilder.Entity<Genre>().HasData(genres);

            // Ajouter les films comme données initiales
            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    Id = 6,
                    Name = "Film seed 1",
                    GenreId = 1,
                    IsAvailable = true
                },
                new Movie
                {
                    Id = 7,
                    Name = "Film seed 2",
                    GenreId = 2,
                    IsAvailable = true
                },
                new Movie
                {
                    Id = 8,
                    Name = "Film seed 3",
                    GenreId = 3,
                    IsAvailable = true
                }
            );
        }
    }
}
