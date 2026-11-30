using System.ComponentModel.DataAnnotations;

namespace CineMontecasteloMvc.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        [Required, StringLength(30)]
        public string Rol { get; set; } = "Usuario";

        //public List<Reserva> Reservas = new List<Reserva>();
    }
}
