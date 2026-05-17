using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using ReservasLaboratorio.Models;

namespace ReservasLaboratorio.Datos
{
    public class EstudianteDatos
    {
        private readonly string _cn = ConfigurationManager
            .ConnectionStrings["ReservaLaboratoriosDB"].ConnectionString;

        public List<Estudiante> Listar()
        {
            var lista = new List<Estudiante>();
            using (var con = new SqlConnection(_cn))
            using (var cmd = new SqlCommand("select * from Estudiantes", con))
            {
                con.Open();
                using (var dr = cmd.ExecuteReader())
                    while (dr.Read())
                    lista.Add(Mapear(dr));
            }
            return lista;
        }

        public Estudiante ObtenerPorId(int id)
        {
            Estudiante obj = null;
            using (var con = new SqlConnection(_cn))
            using (var cmd = new SqlCommand(
                "select * from Estudiantes where IdEstudiante = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                    if (dr.Read()) obj = Mapear(dr);
            }
            return obj;
        }

        public void Insertar(Estudiante e)
        {
            using (var con = new SqlConnection(_cn))
            using (var cmd = new SqlCommand(
                "insert into Estudiantes (Rut, NombreCompleto, Correo, Carrera) " +
                "values (@rut, @nc, @c, @ca)", con))
            {
                cmd.Parameters.AddWithValue("@rut", e.Rut);
                cmd.Parameters.AddWithValue("@nc", e.NombreCompleto);
                cmd.Parameters.AddWithValue("@c", e.Correo);
                cmd.Parameters.AddWithValue("@ca", e.Carrera);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Estudiante e)
        {
            using (var con = new SqlConnection(_cn))
            using (var cmd = new SqlCommand(
                "update Estudiantes set Rut=@rut, NombreCompleto=@nc, Correo=@c, Carrera=@ca " +
                "where IdEstudiante=@id", con))
            {
                cmd.Parameters.AddWithValue("@rut", e.Rut);
                cmd.Parameters.AddWithValue("@nc", e.NombreCompleto);
                cmd.Parameters.AddWithValue("@c", e.Correo);
                cmd.Parameters.AddWithValue("@ca", e.Carrera);
                cmd.Parameters.AddWithValue("@id", e.IdEstudiante);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (var con = new SqlConnection(_cn))
            using (var cmd = new SqlCommand(
                "delete from Estudiantes where IdEstudiante=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private Estudiante Mapear(IDataReader dr) => new Estudiante
        {
            IdEstudiante = Convert.ToInt32(dr["IdEstudiante"]),
            Rut = dr["Rut"].ToString(),
            NombreCompleto = dr["NombreCompleto"].ToString(),
            Correo = dr["Correo"].ToString(),
            Carrera = dr["Carrera"].ToString()
        };
    }
}