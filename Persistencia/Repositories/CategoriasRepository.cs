using SistemaDeGestionJuridico.Datos;
using SistemaDeGestionJuridico.Entidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeGestionJuridico.Datos
{
    public class CategoriasRepository
    {
        public void Guardar(ICategoria NuevaCategoria)
        {
            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {
                    SqlCommand comando = new SqlCommand("INSERT INTO CATEGORIAEMPLEADO (nombre,sueldo) VALUES (@nombre, @sueldo)", conexion);

                    comando.Parameters.AddWithValue("@id_de_categoria", NuevaCategoria.NombreDeJerarquia);
                    comando.Parameters.AddWithValue("@sueldo", NuevaCategoria.Sueldo);


                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }


        public List<string> ObtenerNombres()
        {
            List<string> categorias = new List<string>();
            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {
                    string consulta = "SELECT id_de_categoria FROM CATEGORIAEMPLEADO";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    SqlDataReader lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        categorias.Add((string)lector["nombre"]);

                    }
                    lector.Close();


                }
            }
            catch (Exception) { throw; }
            return categorias;
        }
    }
}

