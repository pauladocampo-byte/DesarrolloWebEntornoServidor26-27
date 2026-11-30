using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CineMontecasteloMvc.ViewModels
{
    public class SalaCheckboxViewModel
    {
        public int Id { get; set; }
        public bool Asignada { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }

    public class PeliculaEditViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Titulo { get; set; } = string.Empty;

        public string? Descripcion { get; set; }
        public string? Genero { get; set; }
        [DisplayName("Año")]
        public int Anio { get; set; }
        public int Duracion { get; set; }
        [Range(typeof(decimal), "0", "100", ErrorMessage = "El precio debe estar entre 0 y 100.")]
        [Required(ErrorMessage = "El precio es obligatorio.")]
        public decimal Precio { get; set; }

        public List<SalaCheckboxViewModel> Salas { get; set; } = new();
    }
}
