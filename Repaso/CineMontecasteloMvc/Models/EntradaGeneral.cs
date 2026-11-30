namespace CineMontecasteloMvc.Models
{
    public class EntradaGeneral : Entrada
    {
        public override decimal CalcularPrecio() => PrecioBase;
    }
}
