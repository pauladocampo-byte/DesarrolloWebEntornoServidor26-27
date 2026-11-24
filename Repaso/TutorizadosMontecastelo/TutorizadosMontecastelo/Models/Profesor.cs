using System.ComponentModel.DataAnnotations;

namespace TutorizadosMontecastelo.Models
{
    public class Profesor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(60, ErrorMessage = "El nombre no puede tener más de 60 caracteres.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(60, ErrorMessage = "El apellido no puede tener más de 60 caracteres.")]
        public string Apellido { get; set; }

        public string NombreCompleto => $"{Nombre} {Apellido}";

        public List<Alumno> Tutorizados { get; set; } = new List<Alumno>();
    }
}
