using CineMontecasteloMvc.Helpers;
using CineMontecasteloMvc.Managers.Interfaces;
using CineMontecasteloMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CineMontecasteloMvc.Data;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace CineMontecasteloMvc.Controllers
{
    public class CestaController : Controller
    {
        private readonly IPeliculaManager _peliculaManager;
        private readonly CineContext _db;
        private const string CestaKey = "Cesta";

        public CestaController(IPeliculaManager peliculaManager, CineContext db)
        {
            _peliculaManager = peliculaManager;
            _db = db;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Agregar(int peliculaId, int cantidad)
        {
            if (cantidad < 1 || cantidad > 10) return BadRequest("Cantidad entre 1 y 10.");
            var pelicula = _peliculaManager.GetById(peliculaId);
            if (pelicula == null) return NotFound();

            var cesta = HttpContext.Session.GetObject<List<CestaItem>>(CestaKey) ?? new List<CestaItem>();
            if (cesta.Any(c => c.PeliculaId == peliculaId && (c.Cantidad < 1 || c.Cantidad > 10))) return BadRequest("La cesta contiene cantidades no válidas.");

            var existente = cesta.FirstOrDefault(c => c.PeliculaId == peliculaId);
            if (existente != null && existente.Cantidad + cantidad > 10) return BadRequest("Máximo 10 entradas por película.");
            if (existente == null)
            {
                cesta.Add(new CestaItem
                {
                    PeliculaId = pelicula.Id,
                    Titulo = pelicula.Titulo,
                    Precio = pelicula.Precio,
                    Cantidad = cantidad
                });
            }
            else
            {
                existente.Cantidad += cantidad;
            }

            HttpContext.Session.SetObject(CestaKey, cesta);

            return RedirectToAction("Cartelera", "Peliculas");
        }

        public IActionResult Index()
        {
            var cesta = HttpContext.Session.GetObject<List<CestaItem>>(CestaKey) ?? new List<CestaItem>();
            return View(cesta);
        }

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirmar(string tipo = "General")
        {
            var cesta = HttpContext.Session.GetObject<List<CestaItem>>(CestaKey) ?? new();
            if (cesta.Count == 0 || cesta.Count > 20 || cesta.Any(x => x.Cantidad is < 1 or > 10) || cesta.GroupBy(x => x.PeliculaId).Any(g => g.Count() > 1)) return BadRequest("La cesta está vacía o contiene cantidades no válidas.");
            if (tipo != "General" && tipo != "Reducida") return BadRequest();
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var reserva = new Reserva { UsuarioId = userId, Fecha = DateTime.UtcNow };
            foreach (var item in cesta)
            {
                var pelicula = await _db.Peliculas.FindAsync(item.PeliculaId);
                if (pelicula == null) return BadRequest("Una película ya no existe.");
                Entrada entrada = tipo == "General" ? new EntradaGeneral { PrecioBase = pelicula.Precio } : new EntradaReducida { PrecioBase = pelicula.Precio };
                var precio = entrada.CalcularPrecio();
                reserva.Detalles.Add(new DetalleReserva { PeliculaId = pelicula.Id, Cantidad = item.Cantidad, Entrada = entrada, PrecioUnitario = precio });
                reserva.Total += precio * item.Cantidad;
            }
            _db.Reservas.Add(reserva);
            await _db.SaveChangesAsync();
            HttpContext.Session.Remove(CestaKey);
            return RedirectToAction(nameof(MisReservas), new { id = reserva.Id });
        }

        [Authorize]
        public async Task<IActionResult> MisReservas(int? id = null)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var query = _db.Reservas.Include(r => r.Detalles).ThenInclude(d => d.Pelicula).Where(r => r.UsuarioId == userId);
            if (id.HasValue) query = query.Where(r => r.Id == id.Value);
            var reservas = await query.OrderByDescending(r => r.Fecha).ToListAsync();
            if (id.HasValue && reservas.Count == 0) return NotFound();
            return View("MisReservas", reservas);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Vaciar()
        {
            HttpContext.Session.Remove(CestaKey);
            return RedirectToAction(nameof(Index));
        }
    }
}
