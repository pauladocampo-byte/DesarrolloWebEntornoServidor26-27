using CineMontecasteloMvc.Models;
using CineMontecasteloMvc.ViewModels;
using Microsoft.AspNetCore.Http;

namespace CineMontecasteloMvc.Managers.Interfaces
{
    public interface IPeliculaManager
    {
        List<Pelicula> GetAll();
        List<Pelicula> GetCartelera();
        Pelicula? GetById(int id);
        Pelicula? GetWithSalas(int id);
        List<Sala> GetAllSalas();

        void Create(Pelicula pelicula, IFormFile? foto);
        void Update(PeliculaEditViewModel model, IFormFile? foto);
        void Delete(int id);

        (byte[]? ImageData, string? MimeType) GetImagen(int id);
    }
}
