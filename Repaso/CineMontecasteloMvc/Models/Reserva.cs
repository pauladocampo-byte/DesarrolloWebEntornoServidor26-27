namespace CineMontecasteloMvc.Models;

public class Reserva
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public DateTime Fecha { get; set; }
    public decimal Total { get; set; }
    public List<DetalleReserva> Detalles { get; set; } = new();
}

public class DetalleReserva
{
    public int Id { get; set; }
    public int ReservaId { get; set; }
    public Reserva? Reserva { get; set; }
    public int PeliculaId { get; set; }
    public Pelicula? Pelicula { get; set; }
    public int Cantidad { get; set; }
    public Entrada? Entrada { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal => PrecioUnitario * Cantidad;
}
