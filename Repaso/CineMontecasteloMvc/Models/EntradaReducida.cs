namespace CineMontecasteloMvc.Models
{
    public sealed class EntradaReducida : Entrada
    {
        // Descuento fijo del 25% sobre el precio base.
        public override decimal CalcularPrecio() => Math.Round(PrecioBase * 0.75m, 2);
    }
}
