using CineMontecasteloMvc.Data;
using CineMontecasteloMvc.Managers.Interfaces;
using CineMontecasteloMvc.Models;
using CineMontecasteloMvc.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace CineMontecasteloMvc.Managers
{
    public class PeliculaManager : IPeliculaManager
    {
        private readonly CineContext _context;

        public PeliculaManager(CineContext context)
        {
            _context = context;
        }

        public List<Pelicula> GetAll()
        {
            return _context.Peliculas
                .OrderBy(p => p.Titulo)
                .ToList();
        }

        public List<Pelicula> GetCartelera()
        {
            return _context.Peliculas
                .Include(p => p.Salas)
                .OrderBy(p => p.Titulo)
                .ToList();
        }

        public Pelicula? GetById(int id)
        {
            return _context.Peliculas.Find(id);
        }

        public Pelicula? GetWithSalas(int id)
        {
            return _context.Peliculas
                .Include(p => p.Salas)
                .FirstOrDefault(p => p.Id == id);
        }

        public List<Sala> GetAllSalas()
        {
            return _context.Salas
                .OrderBy(s => s.Nombre)
                .ToList();
        }

        public void Create(Pelicula pelicula, IFormFile? foto)
        {
            if (foto != null && foto.Length > 0)
            {
                using var ms = new MemoryStream();
                foto.CopyTo(ms);
                pelicula.Foto = ms.ToArray();
                pelicula.FotoMimeType = foto.ContentType;
            }

            _context.Peliculas.Add(pelicula);
            _context.SaveChanges();
        }

        
        public void Delete(int id)
        {
            var pelicula = _context.Peliculas.Find(id);
            if (pelicula == null) return;

            _context.Peliculas.Remove(pelicula);
            _context.SaveChanges();
        }

        public (byte[]? ImageData, string? MimeType) GetImagen(int id)
        {
            var pelicula = _context.Peliculas.Find(id);
            if (pelicula == null || pelicula.Foto == null || string.IsNullOrEmpty(pelicula.FotoMimeType))
                return (null, null);

            return (pelicula.Foto, pelicula.FotoMimeType);
        }
    }
}
