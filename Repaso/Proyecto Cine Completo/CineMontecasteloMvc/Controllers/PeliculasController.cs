using CineMontecasteloMvc.Managers.Interfaces;
using CineMontecasteloMvc.Models;
using CineMontecasteloMvc.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineMontecasteloMvc.Controllers
{
    public class PeliculasController : Controller
    {
        private readonly IPeliculaManager _peliculaManager;

        public PeliculasController(IPeliculaManager peliculaManager)
        {
            _peliculaManager = peliculaManager;
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            var peliculas = _peliculaManager.GetAll();
            return View(peliculas);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Pelicula pelicula, IFormFile? foto)
        {
            if (!ModelState.IsValid)
                return View(pelicula);

            _peliculaManager.Create(pelicula, foto);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var pelicula = _peliculaManager.GetWithSalas(id);
            if (pelicula == null) return NotFound();

            var salas = _peliculaManager.GetAllSalas();

            var vm = new PeliculaEditViewModel
            {
                Id = pelicula.Id,
                Titulo = pelicula.Titulo,
                Descripcion = pelicula.Descripcion,
                Genero = pelicula.Genero,
                Anio = pelicula.Anio,
                Duracion = pelicula.Duracion,
                Precio = pelicula.Precio,
                Salas = salas.Select(s => new SalaCheckboxViewModel
                {
                    Id = s.Id,
                    Asignada = s.PeliculaId == pelicula.Id,
                    Descripcion = $"{s.Nombre} (aforo {s.Aforo})"
                }).ToList()
            };

            return View(vm);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, PeliculaEditViewModel model, IFormFile? foto)
        {
            if (id != model.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                var salas = _peliculaManager.GetAllSalas();
                model.Salas = salas.Select(s => new SalaCheckboxViewModel
                {
                    Id = s.Id,
                    Asignada = model.Salas.FirstOrDefault(x => x.Id == s.Id)?.Asignada ?? (s.PeliculaId == model.Id),
                    Descripcion = $"{s.Nombre} (aforo {s.Aforo})"
                }).ToList();

                return View(model);
            }

            _peliculaManager.Update(model, foto);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Details(int id)
        {
            var pelicula = _peliculaManager.GetWithSalas(id);
            if (pelicula == null) return NotFound();
            return View(pelicula);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var pelicula = _peliculaManager.GetById(id);
            if (pelicula == null) return NotFound();
            return View(pelicula);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _peliculaManager.Delete(id);
            return RedirectToAction(nameof(Index));
        }

        [AllowAnonymous]
        public IActionResult Imagen(int id)
        {
            var (image, mime) = _peliculaManager.GetImagen(id);
            if (image == null || mime == null) return NotFound();
            return File(image, mime);
        }

        [AllowAnonymous]
        public IActionResult Cartelera()
        {
            var peliculas = _peliculaManager.GetCartelera();
            return View(peliculas);
        }
    }
}

