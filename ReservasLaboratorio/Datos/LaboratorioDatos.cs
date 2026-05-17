using ReservasLaboratorio.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ReservasLaboratorio.Datos
{
    public class LaboratorioDatos
    {
        private readonly string _cn = ConfigurationManager
            .ConnectionStrings["ReservaLaboratoriosDB"].ConnectionString;

        public List<Laboratorio> Listar()
        {
            var lista = new List<Laboratorio>();
            using (var con = new SqlConnection(_cn))
            using (var cmd = new SqlCommand("select * from Laboratorios", con))
            {
                con.Open();
                using (var dr = cmd.ExecuteReader())
                    while (dr.Read())
                        lista.Add(Mapear(dr));
            }
            return lista;
        }

        public Laboratorio ObtenerPorId(int id)
        {
            Laboratorio obj = null;
            using (var con = new SqlConnection(_cn))
            using (var cmd = new SqlCommand(
                "select * from Laboratorios where IdLaboratorio=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                    if (dr.Read()) obj = Mapear(dr);
            }

            return obj;
        }

        public void Insertar(Laboratorio lab)
        {
            using (var con = new SqlConnection(_cn))
            using (var cmd = new SqlCommand(
                "insert into Laboratorios (NombreLaboratorio, Capacidad, Ubicacion, Estado) " +
                "values (@nl, @cap, @u, @estado)", con))
            {
                cmd.Parameters.AddWithValue("@nl", lab.NombreLaboratorio);
                cmd.Parameters.AddWithValue("@cap", lab.Capacidad);
                cmd.Parameters.AddWithValue("@u", lab.Ubicacion);
                cmd.Parameters.AddWithValue("@estado", lab.Estado);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Laboratorio lab)
        {
            using (var con = new SqlConnection(_cn))
            using (var cmd = new SqlCommand(
                "update Laboratorios set NombreLaboratorio=@nl, Capacidad=@cap, Ubicacion=@u, Estado=@estado " +
                "where IdLaboratorio=@id", con))
            {
                cmd.Parameters.AddWithValue("@nl", lab.NombreLaboratorio);
                cmd.Parameters.AddWithValue("@cap", lab.Capacidad);
                cmd.Parameters.AddWithValue("@u", lab.Ubicacion);
                cmd.Parameters.AddWithValue("@estado", lab.Estado);
                cmd.Parameters.AddWithValue("@id", lab.IdLaboratorio);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (var con = new SqlConnection(_cn))
            using (var cmd = new SqlCommand(
                "delete from Laboratorios where IdLaboratorio=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private Laboratorio Mapear(IDataReader dr) => new Laboratorio
        {
            IdLaboratorio = Convert.ToInt32(dr["IdLaboratorio"]),
            NombreLaboratorio = dr["NombreLaboratorio"].ToString(),
            Capacidad = Convert.ToInt32(dr["Capacidad"]),
            Ubicacion = dr["Ubicacion"].ToString(),
            Estado = dr["Estado"].ToString()
        };
    }
}