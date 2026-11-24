using Microsoft.EntityFrameworkCore;
using TutorizadosMontecastelo.Data;
using TutorizadosMontecastelo.Models;

namespace TutorizadosMontecastelo.Manager
{
    public class ProfesorManager
    {
        private readonly MontecasteloContext _montecasteloContext;

        public ProfesorManager(MontecasteloContext montecasteloContext)
        {
            this._montecasteloContext = montecasteloContext;
        }

        public void AnadirProfesor(Profesor profesor)
        {
            _montecasteloContext.Profesores.Add(profesor);
            _montecasteloContext.SaveChanges();
        }

        public void ActualizarProfesor(Profesor profesor)
        {
            _montecasteloContext.Profesores.Update(profesor);
            _montecasteloContext.SaveChanges();
        }

        public void EliminarProfesor(int profesorId)
        {
            var profesor = _montecasteloContext.Profesores.Find(profesorId);
            if (profesor != null)
            {
                var alumnosAsignados = _montecasteloContext.Alumnos.Where(a => a.ProfesorId == profesorId).ToList();
                foreach (var alumno in alumnosAsignados)
                {
                    alumno.ProfesorId = null; // Desasignar el profesor del alumno
                }
                _montecasteloContext.Profesores.Remove(profesor);
                _montecasteloContext.SaveChanges();
            }
        }

        public List<Profesor> ObtenerProfesores()
        {
            return _montecasteloContext.Profesores.Include(p=>p.Tutorizados).OrderBy(p => p.Nombre).ToList();
        }

        public Profesor? ObtenerProfesorById(int profesorId)
        {
            return _montecasteloContext.Profesores.Include(p => p.Tutorizados).FirstOrDefault(p => p.Id == profesorId);
        }

        public bool ProfesorExiste(int? profesorId) => profesorId == null || _montecasteloContext.Profesores.Any(p => p.Id == profesorId);


        //public Profesor? GetProfesorById(int id) => ObtenerProfesorById(id);

    }
}
