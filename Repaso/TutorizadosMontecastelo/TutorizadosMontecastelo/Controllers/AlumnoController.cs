
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TutorizadosMontecastelo.Data;
using TutorizadosMontecastelo.Manager;
using TutorizadosMontecastelo.Models;

public class AlumnoController : Controller
{

    private readonly AlumnoManager _alumnoManager;
    private readonly ProfesorManager _profesorManager;

    public AlumnoController(AlumnoManager alumnoManager, ProfesorManager profesorManager)
    {
        _alumnoManager = alumnoManager;
        _profesorManager = profesorManager;
    }

    public IActionResult Index()
    {
        var alumnos = _alumnoManager.ObtenerAlumnos();
        return View(alumnos);
    }

    public IActionResult Details(int id)
    {
        var alumno = _alumnoManager.GetAlumnoById(id);
        if (alumno == null)
        {
            return NotFound();
        }
        return View(alumno);
    }

    //CREATE

    // GET: AlumnoController/Create
    public ActionResult Create()
    {
        ViewBag.Profesores = _profesorManager.ObtenerProfesores();
        return View();
    }

    //Guardar el alumno en la base de datos
    [HttpPost]
    [ValidateAntiForgeryToken]
    // El formulario debe enviarse como multipart/form-data: así ASP.NET Core puede
    // enlazar el archivo recibido en el parámetro "foto" (mismo name que el input).
    public ActionResult Create(Alumno alumno, IFormFile? foto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Profesores = _profesorManager.ObtenerProfesores();
                return View(alumno);
            }

            if (!_profesorManager.ProfesorExiste(alumno.ProfesorId))
                ModelState.AddModelError(nameof(alumno.ProfesorId), "El profesor seleccionado no existe.");
            if (!ModelState.IsValid)
            {
                ViewBag.Profesores = _profesorManager.ObtenerProfesores();
                return View(alumno);
            }

            if (!ProcesarFoto(alumno, foto))
            {
                ViewBag.Profesores = _profesorManager.ObtenerProfesores();
                return View(alumno);
            }

            _alumnoManager.AnadirAlumno(alumno);
            //Es una variable temporal (vive solo un request) que permite mostrar un mensaje en la siguiente vista.
            //Por ejemplo, en Index.cshtml puedes tener:
            TempData["Msg"] = "Alumno creado correctamente.";
            //sirve para pasar información de una acción a otra, solo durante una redirección.
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            ModelState.AddModelError(string.Empty, "No se pudo guardar el alumno. Comprueba que el profesor seleccionado existe.");
            ViewBag.Profesores = _profesorManager.ObtenerProfesores();
            return View(alumno);
        }

    }

    //EDITAR

    // Obtenemos el alumno a editar y lo mostramos en la vista
    // GET: AlumnoController/Edit/5
    public ActionResult Edit(int id)
    {
        var alumno = _alumnoManager.GetAlumnoById(id);
        if (alumno == null) return NotFound();
        ViewBag.Profesores = _profesorManager.ObtenerProfesores();
        return View(alumno);
    }

    // POST: AlumnoController/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    // Si no llega un archivo nuevo, las propiedades de foto no se sustituyen aquí:
    // el manager actualizará el resto de campos conservando la fotografía existente.
    public ActionResult Edit(int id, Alumno alumno, IFormFile? foto)
    {
        try
        {
            if (id != alumno.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewBag.Profesores = _profesorManager.ObtenerProfesores();
                return View(alumno);
            }
            if (!_profesorManager.ProfesorExiste(alumno.ProfesorId))
                ModelState.AddModelError(nameof(alumno.ProfesorId), "El profesor seleccionado no existe.");
            if (!ModelState.IsValid)
            {
                ViewBag.Profesores = _profesorManager.ObtenerProfesores();
                return View(alumno);
            }

            if (!ProcesarFoto(alumno, foto))
            {
                ViewBag.Profesores = _profesorManager.ObtenerProfesores();
                return View(alumno);
            }

            _alumnoManager.ActualizarAlumno(alumno);
            TempData["Msg"] = "Alumno actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            ModelState.AddModelError(string.Empty, "No se pudo actualizar el alumno. Comprueba que el profesor seleccionado existe.");
            ViewBag.Profesores = _profesorManager.ObtenerProfesores();
            return View(alumno);
        }
    }

    // Devuelve false si el MIME no parece de imagen; sin archivo, deja la foto intacta.
    private bool ProcesarFoto(Alumno alumno, IFormFile? foto)
    {
        if (foto is not { Length: > 0 }) return true;

        if (!foto.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError("", "El archivo debe ser una imagen.");
            return false;
        }

        using var stream = new MemoryStream();
        foto.CopyTo(stream);
        alumno.FotoContenido = stream.ToArray();
        alumno.FotoMimeType = foto.ContentType;
        return true;
    }

    // GET: AlumnoController/Delete/5
    public ActionResult Delete(int id)
    {
        var alumno = _alumnoManager.GetAlumnoById(id);
        if (alumno == null) return NotFound();
        return View(alumno); // Vista de confirmación
    }


    // POST: AlumnoController/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Delete(int id, Alumno alumno)
    {
        try
        {
            if (id != alumno.Id) return BadRequest();

            _alumnoManager.EliminarAlumno(id);
            TempData["Msg"] = "Alumno eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            ModelState.AddModelError(string.Empty, "No se pudo borrar el alumno.");
            var existente = _alumnoManager.GetAlumnoById(id);
            return existente == null ? NotFound() : View(existente);
        }
    }


}
