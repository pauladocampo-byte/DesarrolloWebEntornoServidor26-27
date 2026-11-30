namespace CineMontecasteloMvc.Models;

public abstract class Entrada
{
    public int Id { get; set; }
    public decimal PrecioBase { get; set; }
    public abstract decimal CalcularPrecio();
}

public sealed class EntradaGeneral : Entrada
{
    public override decimal CalcularPrecio() => PrecioBase;
}

public sealed class EntradaReducida : Entrada
{
    // Descuento fijo del 25% sobre el precio base.
    public override decimal CalcularPrecio() => Math.Round(PrecioBase * 0.75m, 2);
}
