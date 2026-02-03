using Microsoft.EntityFrameworkCore;
using PC1.Models;

namespace PC1.Datos
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Autor> Autores { get; set; }
        public DbSet<Libro> Libros { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Autores iniciales
            modelBuilder.Entity<Autor>().HasData(
                new Autor { AutorId = 1, Nombre = "Gabriel García Márquez" },
                new Autor { AutorId = 2, Nombre = "Isabel Allende" },
                new Autor { AutorId = 3, Nombre = "Mario Vargas Llosa" }
            );
        }

    }
}
