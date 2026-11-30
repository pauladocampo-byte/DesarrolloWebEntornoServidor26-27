using CineMontecasteloMvc.Data;
using CineMontecasteloMvc.Managers.Interfaces;
using CineMontecasteloMvc.Models;
using Microsoft.AspNetCore.Identity;

namespace CineMontecasteloMvc.Managers
{
    public class UsuarioManager : IUsuarioManager
    {
        private readonly CineContext _context;
        private readonly IPasswordHasher<Usuario> _hasher;

        public UsuarioManager(CineContext context, IPasswordHasher<Usuario> hasher)
        {
            _context = context;
            _hasher = hasher;
        }

        public Usuario? Authenticate(string nombreUsuario, string password)
        {
            var user = _context.Usuarios
                .SingleOrDefault(u => u.NombreUsuario == nombreUsuario);

            if (user == null)
                return null;

            if (_hasher.VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Failed)
                return null;

            return user;
        }
    }
}
