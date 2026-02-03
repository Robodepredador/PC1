using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PC1.Models
{
    public class Libro
    {
        [Key]
        public int CodigoLibro { get; set; }

        [Required]
        [StringLength(200)]
        public string Titulo { get; set; }

        [Required]
        [Display(Name = "Autor")]
        public int AutorId { get; set; }

        [ForeignKey(nameof(AutorId))]
        public Autor Autor { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Publicación")]
        public DateTime FechaPublicacion { get; set; }

        [Required]
        [StringLength(20)]
        public string Estado { get; set; }

    }
}
