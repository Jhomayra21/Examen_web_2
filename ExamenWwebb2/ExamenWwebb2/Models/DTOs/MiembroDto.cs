using System.ComponentModel.DataAnnotations;

namespace ExamenWwebb2.Models.DTOs
{
    public class MiembroDto
    {
        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Apellido { get; set; } = string.Empty;
        [Required]
        public string Rol { get; set; } = string.Empty;
    }
    public class RegisterMiembroDto
    {
        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Apellido { get; set; } = string.Empty;
        [Required]
        public string Rol { get; set; } = string.Empty;
    }
    public class UpdateMiembroDto
    {
        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Apellido { get; set; } = string.Empty;
        [Required]
        public string Rol { get; set; } = string.Empty;
    }
    public class DeleteMiembroDto
    {
        [Required]
        public int IdResponsable { get; set; }
    }

}
