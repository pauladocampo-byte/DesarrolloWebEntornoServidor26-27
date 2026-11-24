
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TutorizadosMontecastelo.Models;
using TutorizadosMontecastelo.Data;
using TutorizadosMontecastelo.Manager;

public class ProfesorController : Controller
{
    private readonly ProfesorManager _profesorManager;

    public ProfesorController(ProfesorManager profesorManager)
    {
        _profesorManager = profesorManager;
    }

    public IActionResult Index()
    {
        var profesores = _profesorManager.ObtenerProfesores();
        return View(profesores);
    }

    public IActionResult Details(int id)
    {
        var profesor = _profesorManager.ObtenerProfesorById(id);
        if (profesor == null)
        {
            return NotFound();
        }
        return View(profesor);
    }

    //CREATE
    //Es el get para mostrar en la vista el formulario de creación de un profesor vacía para que el usuario la rellene
    public IActionResult Create()
    {
        return View();
    }


    //Es el post, envia los datos del formulario de creación de un profesor al servidor para que se guarden en la base de datos
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Profesor profesor)
    {
        if (ModelState.IsValid)
        {
            _profesorManager.AnadirProfesor(profesor);

            //Sirve para enviar información a la vista que se va a mostrar después de la redirección, en este caso un mensaje de éxito
            TempData["Msg"] = "Profesor creado correctamente.";
            return RedirectToAction("Index");
        }
        return View(profesor);
    }

    //EDIT
    //Este método es el GET para mostrar en la vista el formulario de edición de un profesor con los datos del profesor a editar
    public IActionResult Edit(int id)
    {
        var profesor = _profesorManager.ObtenerProfesorById(id);
        if (profesor == null)
        {
            return NotFound();
        }
        return View(profesor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Profesor profesor)
    {
        if (id != profesor.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            _profesorManager.ActualizarProfesor(profesor);
            TempData["Msg"] = "Profesor actualizado correctamente.";
            return RedirectToAction("Index");
        }
        return View(profesor);
    }

    //DELETE
    //Este método es el GET para mostrar en la vista el formulario de eliminación de un profesor con los datos del profesor a eliminar
    public IActionResult Delete(int id)
    {
        var profesor = _profesorManager.ObtenerProfesorById(id);
        if (profesor == null)
        {
            return NotFound();
        }
        return View(profesor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var profesor = _profesorManager.ObtenerProfesorById(id);
        if (profesor == null)
        {
            return NotFound();
        }

        _profesorManager.EliminarProfesor(id);
        TempData["Msg"] = "Profesor eliminado correctamente.";
        return RedirectToAction("Index");
    }
}
