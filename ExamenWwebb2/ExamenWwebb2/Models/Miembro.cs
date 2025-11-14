using System.ComponentModel.DataAnnotations;

namespace ExamenWwebb2.Models
{
    public class Miembro
    {
        public int IdResponsable { get; set; }
        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Apellido { get; set; } = string.Empty;
        [Required]
        public string Rol { get; set; } = string.Empty;
    }
}
