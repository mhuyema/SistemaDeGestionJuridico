using SistemaDeGestionJuridico.Entidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeGestionJuridico.Datos
{
    public class EstudioRepository: IRepository<Estudio>
    {

        public Estudio Get(int id)
        {

            Estudio estudiojuridico = new Estudio();

            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {
                    string consulta = "SELECT * from ESTUDIO WHERE id_estudio = @id";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@id", id);
                    SqlDataReader lector = comando.ExecuteReader();
                    if (lector.Read())
                    {
                        {
                            estudiojuridico.IdEstudio = (int)lector["id_estudio"];
                            estudiojuridico.Nombre = (string)lector["nombre"];
                            

                        }
                        lector.Close();

                    }
                    else

                    {
                        return null;
                    }
                }
            }
            catch (Exception) { throw; }
            return estudiojuridico;
        }


        public void Guardar(Estudio nuevoEstudio)
        {
            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {
                    SqlCommand comando = new SqlCommand("INSERT INTO ESTUDIO (nombre) VALUES (@nombre)", conexion);

                    comando.Parameters.AddWithValue("@nombre", nuevoEstudio.Nombre);

                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Borrar(int id)
        {
            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {
                    string consulta = "DELETE from ESTUDIO WHERE id_estudio = @id";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();

                }
            }
            catch (Exception) { throw; }
        }

        public void Modificar(Estudio valor)
        {

            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {
                    string consulta = "UPDATE ESTUDIO SET nombre = @nombre WHERE id_estudio = @id";
                    SqlCommand comando = new SqlCommand(consulta, conexion); 
                   comando.Parameters.AddWithValue("@nombre", valor.Nombre);
                   comando.Parameters.AddWithValue("@id", valor.IdEstudio);
                     comando.ExecuteNonQuery();
                }
            }
            catch (Exception) { throw; }


        }



        public List<Estudio> ObtenerTodos()
        {
            var listaDeEstudios = new List<Estudio>();
            string consulta = " SELECT id_estudio,nombre FROM ESTUDIO";

            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {

                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    SqlDataReader lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        Estudio estudio = new Estudio();
                        estudio.IdEstudio = (int)lector["id_estudio"];
                        estudio.Nombre = (string)lector["nombre"];
                 
                        listaDeEstudios.Add(estudio);

                    }
                    lector.Close();


                }
            }
            catch (Exception) { throw; }
            return listaDeEstudios;


        }

    }
}
