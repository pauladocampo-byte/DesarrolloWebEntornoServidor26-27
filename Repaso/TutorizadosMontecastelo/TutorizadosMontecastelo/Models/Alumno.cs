using System.ComponentModel.DataAnnotations;

namespace TutorizadosMontecastelo.Models
{
    public class Alumno
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(60, ErrorMessage = "El nombre no puede tener más de 60 caracteres.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(60, ErrorMessage = "El apellido no puede tener más de 60 caracteres.")]
        public string Apellido { get; set; }

        [StringLength(60, ErrorMessage = "El segundo apellido no puede tener más de 60 caracteres.")]
        public string Apellido2 { get; set; }

        [StringLength(500, ErrorMessage = "Las aficiones no pueden tener más de 500 caracteres.")]
        public string Aficciones { get; set; }

        [StringLength(200, ErrorMessage = "Las observaciones no pueden tener más de 200 caracteres.")]
        [Display (Name = "Dirección")]
        public string Direccion { get; set; }

        [StringLength(1000, ErrorMessage = "Las observaciones no pueden tener más de 1000 caracteres.")]
        public string Observaciones { get; set; }
        
        [StringLength(1000, ErrorMessage = "Las observaciones internas no pueden tener más de 1000 caracteres.")]
        public string ObservacionesInternas { get; set; }

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        [DataType(DataType.Date, ErrorMessage = "La fecha de nacimiento debe ser una fecha válida.")]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime FechaNacimiento { get; set; }

        public Profesor? Profesor { get; set; }

        public int? ProfesorId { get; set; }

        // La imagen se almacena como bytes; el MIME indica al navegador cómo interpretarlos.
        [Display(Name = "Fotografía")]
        public byte[]? FotoContenido { get; set; }
        public string? FotoMimeType { get; set; }

        // Prepara la imagen para HTML; no modifica ni guarda una copia Base64 de los bytes.
        public string? ObtenerFotoDataUri()
        {
            if (FotoContenido is not { Length: > 0 } || string.IsNullOrWhiteSpace(FotoMimeType))
                return null;

            return $"data:{FotoMimeType};base64,{Convert.ToBase64String(FotoContenido)}";
        }

    }
}
