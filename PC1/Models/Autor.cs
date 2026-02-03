using System.ComponentModel.DataAnnotations;

namespace PC1.Models
{
    public class Autor
    {
        [Key]
        public int AutorId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        public ICollection<Libro> Libros { get; set; } = new List<Libro>();

    }
}
