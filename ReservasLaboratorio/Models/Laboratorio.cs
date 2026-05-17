using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ReservasLaboratorio.Models
{
    public class Laboratorio
    {
        public int IdLaboratorio { get; set; }
        public string NombreLaboratorio { get; set; }
        public int Capacidad { get; set; }
        public string Ubicacion { get; set; }
        public string Estado { get; set; }
    }
}