using System.ComponentModel.DataAnnotations;

namespace ExamenWwebb2.Models
{
    public class Tarea
    {
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Titulo { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public string Descripcion { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        [Required]
        public string Estado { get; set; } = string.Empty;
        [Required]
        public ICollection<Miembro>? IdResponsable { get; set; }
        [Required]
        public ICollection<Prioridad>? IdPrioridad { get; set; }

    }
}
