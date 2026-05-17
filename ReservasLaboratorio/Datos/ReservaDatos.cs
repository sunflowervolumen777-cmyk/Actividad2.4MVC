using ReservasLaboratorio.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ReservasLaboratorio.Datos
{
    public class ReservaDatos
    {
        private readonly string _cn = ConfigurationManager
            .ConnectionStrings["ReservaLaboratoriosDB"].ConnectionString;

        public List<Reserva> Listar()
        {
            var lista = new List<Reserva>();
            using (var con = new SqlConnection(_cn))
            using (var cmd = new SqlCommand(@"
                select r.*,
                        e.NombreCompleto as NombreEstudiante,
                        l.NombreLaboratorio as NombreLaboratorio
                from Reservas r
                inner join Estudiantes e on r.IdEstudiante = e.IdEstudiante
                inner join Laboratorios l on r.IdLaboratorio = l.IdLaboratorio", con))
            {
                con.Open();
                using (var dr = cmd.ExecuteReader())
                    while (dr.Read())   
                        lista.Add(Mapear(dr));
            }
            return lista;
        }

        public Reserva ObtenerPorId(int id)
        {
            Reserva obj = null;
            using (var con = new SqlConnection(_cn))
            using (var cmd = new SqlCommand(@"
                select r.*,
                       e.NombreCompleto as NombreEstudiante,
                       l.NombreLaboratorio as NombreLaboratorio
                from Reservas r
                inner join Estudiantes  e on r.IdEstudiante  = e.IdEstudiante
                inner join Laboratorios l on r.IdLaboratorio = l.IdLaboratorio
                where r.IdReserva = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                    if (dr.Read()) obj = Mapear(dr);
            }
            return obj;
        }

        public void Insertar(Reserva r)
        {
            using (var con = new SqlConnection(_cn))
            using (var cmd = new SqlCommand(
                "insert into Reservas (IdEstudiante, IdLaboratorio, FechaReserva, HoraInicio, HoraTermino, Motivo, EstadoReserva) " +
                "values (@ide, @idl, @f, @hi, @ht, @m, @er)", con))
            {
                cmd.Parameters.AddWithValue("@ide", r.IdEstudiante);
                cmd.Parameters.AddWithValue("@idl", r.IdLaboratorio);
                cmd.Parameters.AddWithValue("@f", r.FechaReserva);
                cmd.Parameters.AddWithValue("@hi", r.HoraInicio);
                cmd.Parameters.AddWithValue("@ht", r.HoraTermino);
                cmd.Parameters.AddWithValue("@m", r.Motivo);
                cmd.Parameters.AddWithValue("@er", r.EstadoReserva);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Reserva r)
        {
            using (var con = new SqlConnection(_cn))
            using (var cmd = new SqlCommand(
                "update Reservas set IdEstudiante=@ide, IdLaboratorio=@idl, FechaReserva=@f," +
                "HoraInicio=@hi, HoraTermino=@ht, Motivo=@m, EstadoReserva=@er " +
                "where IdReserva=@id", con))
            {
                cmd.Parameters.AddWithValue("@ide", r.IdEstudiante);
                cmd.Parameters.AddWithValue("@idl", r.IdLaboratorio);
                cmd.Parameters.AddWithValue("@f", r.FechaReserva);
                cmd.Parameters.AddWithValue("@hi", r.HoraInicio);
                cmd.Parameters.AddWithValue("@ht", r.HoraTermino);
                cmd.Parameters.AddWithValue("@m", r.Motivo);
                cmd.Parameters.AddWithValue("@er", r.EstadoReserva);
                cmd.Parameters.AddWithValue("@id", r.IdReserva);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (var con = new SqlConnection(_cn))
            using (var cmd = new SqlCommand(
                "delete from Reservas where IdReserva=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private Reserva Mapear(IDataReader dr) => new Reserva
        {
            IdReserva = Convert.ToInt32(dr["IdReserva"]),
            IdEstudiante = Convert.ToInt32(dr["IdEstudiante"]),
            IdLaboratorio = Convert.ToInt32(dr["IdLaboratorio"]),
            FechaReserva = Convert.ToDateTime(dr["FechaReserva"]),
            HoraInicio = (TimeSpan)dr["HoraInicio"],
            HoraTermino = (TimeSpan)dr["HoraTermino"],
            Motivo = dr["Motivo"].ToString(),
            EstadoReserva = dr["EstadoReserva"].ToString(),
            NombreEstudiante = dr["NombreEstudiante"].ToString(),
            NombreLaboratorio = dr["NombreLaboratorio"].ToString()
        };
    }
}