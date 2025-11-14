using System.ComponentModel.DataAnnotations;

namespace ExamenWwebb2.Models.DTOs
{
    public class TareaDto
    {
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
    public class RegisterTareaDto
    {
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
    public class UpdateTareaDto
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
    public class DeleteTareaDto
    {
        [Required]
        public int Id { get; set; }
    }
}
