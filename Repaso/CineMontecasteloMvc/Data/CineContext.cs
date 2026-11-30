using CineMontecasteloMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace CineMontecasteloMvc.Data
{
    public class CineContext : DbContext
    {
        public CineContext(DbContextOptions<CineContext> options) : base(options)
        {
        }

        public DbSet<Pelicula> Peliculas => Set<Pelicula>();
        public DbSet<Sala> Salas => Set<Sala>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Reserva> Reservas => Set<Reserva>();
        public DbSet<DetalleReserva> DetallesReserva => Set<DetalleReserva>();
        public DbSet<Entrada> Entradas => Set<Entrada>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Pelicula>()
                .Property(p => p.Precio)
                .HasPrecision(6, 2);
            modelBuilder.Entity<Entrada>().HasDiscriminator<string>("TipoEntrada")
                .HasValue<EntradaGeneral>("General").HasValue<EntradaReducida>("Reducida");
            modelBuilder.Entity<Entrada>().Property<string>("TipoEntrada").HasMaxLength(8);
            modelBuilder.Entity<Entrada>().Property(e => e.PrecioBase).HasPrecision(6, 2);
            modelBuilder.Entity<Reserva>().Property(r => r.Total).HasPrecision(8, 2);
            modelBuilder.Entity<DetalleReserva>().Property(d => d.PrecioUnitario).HasPrecision(6, 2);

            modelBuilder.Entity<Sala>()
                .HasOne(s => s.Pelicula)
                .WithMany(p => p.Salas)
                .HasForeignKey(s => s.PeliculaId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Usuario>().HasIndex(u => u.NombreUsuario).IsUnique();

           
        }
    }
}
