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

            modelBuilder.Entity<Pelicula>().HasData(
                new Pelicula
                {
                    Id = 1,
                    Titulo = "Pelicula 1",
                    Descripcion = "Descripcion de la pelicula 1",
                    Genero = "Accion",
                    Anio = 2023,
                    Duracion = 120,
                    Precio = 10.00m
                },
                new Pelicula
                {
                    Id=2,
                    Titulo = "Pelicula 2",
                    Descripcion = "Descripcion de la pelicula 2",
                    Genero = "Comedia",
                    Anio = 2022,
                    Duracion = 90,
                    Precio = 8.00m
                });
            modelBuilder.Entity<Sala>().HasData(
                new Sala
                {
                    Id = 1,
                    Nombre = "Sala 1",
                    Aforo = 100,
                    PeliculaId = 1
                },
                new Sala
                {
                    Id = 2,
                    Nombre = "Sala 2",
                    Aforo = 80,
                    PeliculaId = 2
                },
                new Sala
                {
                    Id= 3,
                    Nombre = "Sala 3",
                    Aforo = 120,
                    PeliculaId= null
                });
        }
    }
}
