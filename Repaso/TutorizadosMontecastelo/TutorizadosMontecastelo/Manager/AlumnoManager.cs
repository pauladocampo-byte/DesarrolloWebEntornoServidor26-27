using Microsoft.EntityFrameworkCore;
using TutorizadosMontecastelo.Data;
using TutorizadosMontecastelo.Models;

namespace TutorizadosMontecastelo.Manager
{
    public class AlumnoManager
    {
        private readonly MontecasteloContext _montecasteloContext;

        public AlumnoManager(MontecasteloContext montecasteloContext)
        {
            this._montecasteloContext = montecasteloContext;
        }

        public void AnadirAlumno(Alumno alumno)
        {
            _montecasteloContext.Alumnos.Add(alumno);
            _montecasteloContext.SaveChanges();
        }

        public void ActualizarAlumno(Alumno alumno)
        {
            // Se carga la entidad persistida para modificarla, no se marca como completo
            // un objeto parcial enviado por el formulario. Sin foto nueva se conserva la anterior.
            var existente = _montecasteloContext.Alumnos.Find(alumno.Id)
                ?? throw new InvalidOperationException($"No existe el alumno con id {alumno.Id}.");

            existente.Nombre = alumno.Nombre;
            existente.Apellido = alumno.Apellido;
            existente.Apellido2 = alumno.Apellido2;
            existente.Aficciones = alumno.Aficciones;
            existente.Direccion = alumno.Direccion;
            existente.Observaciones = alumno.Observaciones;
            existente.ObservacionesInternas = alumno.ObservacionesInternas;
            existente.FechaNacimiento = alumno.FechaNacimiento;
            existente.ProfesorId = alumno.ProfesorId;

            if (alumno.FotoContenido is { Length: > 0 })
            {
                existente.FotoContenido = alumno.FotoContenido;
                existente.FotoMimeType = alumno.FotoMimeType;
            }

            _montecasteloContext.SaveChanges();

            //var existente = _montecasteloContext.Alumnos.Find(alumno.Id);
            //if (existente == null) return;
            //existente.Nombre = alumno.Nombre;
            //existente.Apellido = alumno.Apellido;
            //existente.Apellido2 = alumno.Apellido2;
            //existente.Aficciones = alumno.Aficciones;
            //existente.Direccion = alumno.Direccion;
            //existente.Observaciones = alumno.Observaciones;
            //existente.ObservacionesInternas = alumno.ObservacionesInternas;
            //existente.FechaNacimiento = alumno.FechaNacimiento;
            //existente.ProfesorId = alumno.ProfesorId;
            //if (alumno.FotoContenido is not null)
            //{
            //    existente.FotoContenido = alumno.FotoContenido;
            //    existente.FotoMimeType = alumno.FotoMimeType;
            //}
            //_montecasteloContext.SaveChanges();
        }

        public void EliminarAlumno(int alumnoId)
        {
            var alumno = _montecasteloContext.Alumnos.Find(alumnoId);
            if (alumno != null)
            {
                _montecasteloContext.Alumnos.Remove(alumno);
                _montecasteloContext.SaveChanges();
            }
        }

        public List<Alumno> ObtenerAlumnos()
        {
            return _montecasteloContext.Alumnos.Include(a => a.Profesor).OrderBy(a => a.Nombre).ToList();
        }

        public Alumno? GetAlumnoById(int alumnoId)
        {
            return _montecasteloContext.Alumnos.Include(a => a.Profesor).FirstOrDefault(a => a.Id == alumnoId);
        }
    }
}
