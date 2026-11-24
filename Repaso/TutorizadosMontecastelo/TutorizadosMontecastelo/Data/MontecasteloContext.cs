using Microsoft.EntityFrameworkCore;
using TutorizadosMontecastelo.Models;

namespace TutorizadosMontecastelo.Data
{
    public class MontecasteloContext : DbContext
    {
        public MontecasteloContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<Profesor> Profesores { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //// Configuración de la relación entre Alumno y Profesor
            //modelBuilder.Entity<Alumno>()
            //    .HasOne(a => a.Profesor)
            //    .WithMany()
            //    .HasForeignKey(a => a.ProfesorId)
            //    .OnDelete(DeleteBehavior.ClientSetNull); // Si un profesor se elimina, los alumnos asociados tendrán ProfesorId en null
            modelBuilder.Entity<Alumno>().HasData(
                new Alumno
                {
                    Id = 1,
                    Nombre = "Juan",
                    Apellido = "Pérez",
                    Apellido2 = "García",
                    Aficciones = "Fútbol, lectura",
                    Direccion = "Calle Falsa 123",
                    Observaciones = "Alumno destacado en matemáticas.",
                    ObservacionesInternas = "Requiere seguimiento adicional en ciencias.",
                    FechaNacimiento = new DateTime(2005, 5, 15),
                    ProfesorId = 1
                },
                new Alumno
                {
                    Id = 2,
                    Nombre = "María",
                    Apellido = "López",
                    Apellido2 = "Martínez",
                    Aficciones = "Música, pintura",
                    Direccion = "Avenida Siempre Viva 456",
                    Observaciones = "Participa activamente en actividades extracurriculares.",
                    ObservacionesInternas = "Necesita mejorar la asistencia a clases.",
                    FechaNacimiento = new DateTime(2006, 8, 22),
                    ProfesorId = 2
                }
            );
            modelBuilder.Entity<Profesor>().HasData(
                new Profesor
                {
                    Id = 1,
                    Nombre = "Carlos",
                    Apellido = "Gómez"
                },
                new Profesor
                {
                    Id = 2,
                    Nombre = "Ana",
                    Apellido = "Ramírez"
                }
            );
        }

    }
}
