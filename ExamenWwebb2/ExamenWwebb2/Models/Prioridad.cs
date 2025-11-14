using System.ComponentModel.DataAnnotations;

namespace ExamenWwebb2.Models
{
    public class Prioridad
    {
        public int IdPrioridad { get; set; }
        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;
    }
}
