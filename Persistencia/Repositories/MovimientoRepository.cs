using SistemaDeGestionJuridico.Datos;
using SistemaDeGestionJuridico.Entidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeGestionJuridico.Datos
{
    public class MovimientoRepository : IRepository<Movimiento>
    {
        public Movimiento Get(int id)
        {
            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {
                    Movimiento movimiento = new Movimiento();
                    string consulta = "SELECT * FROM MOVIMIENTO WHERE id_movimiento = @id";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@id", id);
                    SqlDataReader lector = comando.ExecuteReader();
                    if (lector.Read())
                    {
                        movimiento.Descripcion = (string)lector["descripcion"];
                        movimiento.TipoDeMovimiento = (string)lector["tipo_movimiento"];
                        movimiento.IdAuto = (int)lector["id_auto"];
                        movimiento.Fecha = (DateTime)lector["Fecha"];
                        movimiento.IdMovimiento = (int)lector["id_movimiento"];

                        lector.Close();
                    }
                    else
                    {
                        return null;
                    }
                    return movimiento;
                }
            }
            catch (Exception) { throw; }
        }

        public int Guardar(Movimiento mov)
        {
            try
            {
                string consulta = "INSERT INTO MOVIMIENTO(descripcion,id_auto,tipo_movimiento,fecha) VALUES (@descripcion,@tipo_movimiento,@fecha,@id_auto); SELECT SCOPE_IDENTITY()";
                using (var conexion = new AccesoDatos().obtenerConexion())
                {
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@descripcion", mov.Descripcion);
                    comando.Parameters.AddWithValue("@tipo_movimiento", mov.TipoDeMovimiento);
                    comando.Parameters.AddWithValue("@fecha", mov.Fecha);
                    comando.Parameters.AddWithValue("@id_auto", mov.IdAuto);
                    int id = Convert.ToInt32(comando.ExecuteScalar());
                    return id;
                }
            }
            catch { throw; }
        }

        public void Borrar(int id)
        {
            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {
                    string consulta = "DELETE FROM MOVIMIENTO WHERE id_movimiento = @id";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();
                }

            }
            catch { throw; }
        }


        public void Modificar(Movimiento valor)
        {

            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {
                    string consulta = "UPDATE MOVIMIENTO " +
                        "SET id_auto = @id_auto," +
                        "descripcion = @descripcion," +
                        " tipo_movimiento = @tipo_movimiento " +
                        "WHERE id_movimiento = @id";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@descripcion", valor.Descripcion);
                    comando.Parameters.AddWithValue("@id_auto", valor.IdAuto);
                    comando.Parameters.AddWithValue("@tipo_movimiento", valor.TipoDeMovimiento);
                    comando.Parameters.AddWithValue("@id", valor.IdMovimiento);

                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception) { throw; }
        }



        public List<Movimiento> ObtenerTodos()
        {
            var listaDeMovimientos = new List<Movimiento>();
            string consulta = " SELECT id_movimiento,id_auto,descripcion,tipo_movimiento,fecha FROM MOVIMIENTO";

            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {

                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    SqlDataReader lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        Movimiento mov = new Movimiento();
                        mov.Fecha = (DateTime)lector["fecha"];
                        mov.Descripcion = (string)lector["descripcion"];
                        mov.TipoDeMovimiento = (string)lector["tipo_movimiento"];
                        mov.IdAuto = (int)lector["id_auto"];
                        mov.IdMovimiento = (int)lector["id_movimiento"];


                        listaDeMovimientos.Add(mov);

                    }
                    lector.Close();


                }
            }
            catch (Exception) { throw; }
            return listaDeMovimientos;


        }


    }
}

