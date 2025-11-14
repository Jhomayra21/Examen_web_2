using System.ComponentModel.DataAnnotations;

namespace ExamenWwebb2.Models.DTOs
{
    public class PrioridadDto
    {
        public int IdPrioridad { get; set; }
        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;
    }
}
