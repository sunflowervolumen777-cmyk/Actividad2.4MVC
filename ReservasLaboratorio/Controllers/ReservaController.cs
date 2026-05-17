using ReservasLaboratorio.Datos;
using ReservasLaboratorio.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ReservasLaboratorio.Controllers
{
    public class ReservaController : Controller
    {
        ReservaDatos _datos = new ReservaDatos();
        EstudianteDatos _estDatos = new EstudianteDatos();
        LaboratorioDatos _labDatos = new LaboratorioDatos();

        private void CargarListas()
        {
            ViewBag.Estudiantes = new SelectList(_estDatos.Listar(), "IdEstudiante", "NombreCompleto");
            ViewBag.Laboratorios = new SelectList(_labDatos.Listar(), "IdLaboratorio", "NombreLaboratorio");
        }

        public ActionResult Index()
        {
            return View(_datos.Listar());
        }

        public ActionResult Crear()
        {
            CargarListas();
            return View(new Reserva());
        }

        [HttpPost]
        public ActionResult Crear(Reserva r)
        {
            _datos.Insertar(r);
            return RedirectToAction("Index");
        }

        public ActionResult Editar(int id)
        {
            CargarListas();
            return View(_datos.ObtenerPorId(id));
        }

        [HttpPost]
        public ActionResult Editar(Reserva r)
        {
            _datos.Actualizar(r);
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
