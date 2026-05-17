using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ReservasLaboratorio.Models
{
    public class Reserva
    {
        public int IdReserva {  get; set; }
        public int IdEstudiante { get; set; }
        public int IdLaboratorio { get; set; }
        public DateTime FechaReserva { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraTermino { get; set; }
        public string Motivo { get; set; }
        public string EstadoReserva { get; set; }

        // para mostrar en views
        public string NombreEstudiante { get; set; }
        public string NombreLaboratorio { get; set; }
    }
}