using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ReservasLaboratorio.Models;
using ReservasLaboratorio.Datos;
using System.Web.Mvc;

namespace ReservasLaboratorio.Controllers
{
    public class LaboratorioController : Controller
    {
        LaboratorioDatos _datos = new LaboratorioDatos();

        public ActionResult Index()
        {
            return View(_datos.Listar());
        }

        public ActionResult Crear()
        {
            return View(new Laboratorio());
        }

        [HttpPost]
        public ActionResult Crear(Laboratorio lab)
        {
            _datos.Insertar(lab);
            return RedirectToAction("Index");
        }

        public ActionResult Editar(int id)
        {
            return View(_datos.ObtenerPorId(id));
        }

        [HttpPost]
        public ActionResult Editar(Laboratorio lab)
        {
            _datos.Actualizar(lab);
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