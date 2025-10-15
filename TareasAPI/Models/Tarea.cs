using System.ComponentModel.DataAnnotations;

namespace TareasAPI.Models
{
    public class Tarea
    {
        [Key] // Atributo que le dice a Entity Framework que esta es la clave primaria.
        public int Id { get; set; }

        [Required] // Atributo que indica que este campo es obligatorio.
        [MaxLength(200)] // Define un largo máximo para el título.
        public string? Titulo { get; set; }

        public string? Descripcion { get; set; } // La descripción es opcional.

        public bool Completada { get; set; } = false; // Por defecto, una tarea no está completada.

        [Required]
        [MaxLength(50)]
        public string? Estado { get; set; } = "Pendiente";
    }
}