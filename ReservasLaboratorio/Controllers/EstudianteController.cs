using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ReservasLaboratorio.Models;
using ReservasLaboratorio.Datos;
using System.Web.Mvc;

namespace ReservasLaboratorio.Controllers
{
    public class EstudianteController : Controller
    {
        EstudianteDatos _datos = new EstudianteDatos();

        public ActionResult Index()
        {
            return View(_datos.Listar());
        }

        public ActionResult Crear()
        {
            return View(new Estudiante());
        }

        [HttpPost]
        public ActionResult Crear(Estudiante e)
        {
            _datos.Insertar(e);
            return RedirectToAction("Index");
        }

        public ActionResult Editar(int id)
        {
            return View(_datos.ObtenerPorId(id));
        }

        [HttpPost]
        public ActionResult Editar(Estudiante e)
        {
            _datos.Actualizar(e);
            return RedirectToAction("Index");
        }

        public ActionResult Eliminar(int id)
        {
            return View(_datos.ObtenerPorId(id));
        }

        [HttpPost, ActionName("Eliminar")]
        public ActionResult ConfirmarEliminar(int id)
        {
            _datos.Eliminar(id);
            return RedirectToAction("Index");
        }
    }
}