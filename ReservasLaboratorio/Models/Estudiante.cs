using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ReservasLaboratorio.Models
{
    public class Estudiante
    {
        public int IdEstudiante { get; set; }
        public string Rut { get; set; }
        public string NombreCompleto { get; set; }
        public string Correo { get; set; }
        public string Carrera { get; set; }
    }
}