namespace CineMontecasteloMvc.Models;

public abstract class Entrada
{
    public int Id { get; set; }
    public decimal PrecioBase { get; set; }
    public abstract decimal CalcularPrecio();
}




