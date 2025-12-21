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
    public class AutoRepository : IRepository<Auto>
    {
        public Auto Get(int id) 
        {
            Auto auto = new Auto();

            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {
                    string consulta = "SELECT * FROM AUTO WHERE id_auto = @id";

                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@id", id);
                    SqlDataReader lector = comando.ExecuteReader();

                    if (lector.Read())
                    {
                        auto.IdAuto = (int)lector["id_auto"];
                        auto.IdCliente = (int)lector["id_cliente"];
                        auto.NumeroDeExpediente = (string)lector["numero_de_expediente"];
                        auto.DescripcionGeneral = (string)lector["descripcion"];
                        auto.JuzgadoOTribunal = (string)lector["juzgado_o_tribunal"];
                        auto.Nombre = (string)lector["nombre"];
                        auto.idResponsable = (int)lector["id_empleado_responsable"];

                    }
                    else { return null; }

                }
            }
            catch (Exception) { throw; };


            return auto;
        }

        public int Guardar(Auto auto) 
        {
            try { 
                using(var conexion = new AccesoDatos().obtenerConexion()) 
                {

                    string consulta = "INSERT INTO AUTO(id_cliente,numero_de_expediente,descripcion,juzgado_o_tribunal,nombre,id_empleado_responsable) VALUES (@id_cliente,@numero_de_expediente,@descripcion,@juzgado_o_tribunal,@nombre,@id_empleado_responsable); SELECT SCOPE_IDENTITY()";

                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@id_cliente", auto.IdCliente);
                    comando.Parameters.AddWithValue("@numero_de_expediente", auto.NumeroDeExpediente);
                    comando.Parameters.AddWithValue("@descripcion", auto.DescripcionGeneral);
                    comando.Parameters.AddWithValue("@juzgado_o_tribunal", auto.JuzgadoOTribunal);
                    comando.Parameters.AddWithValue("@nombre", auto.Nombre);
                    comando.Parameters.AddWithValue("@id_empleado_responsable", auto.idResponsable);

                    int id = Convert.ToInt32(comando.ExecuteScalar());
                    return id;

                }            
            }catch (Exception) { throw; }
        }


        public void Modificar(Auto auto) 
        {

            try 
            {
                using (var conexion = new AccesoDatos().obtenerConexion()) 
                {
                    string consulta = "UPDATE AUTO SET " +
                        "id_cliente = @id_cliente," +
                        "numero_de_expediente = @numero_de_expediente," +
                        "descripcion = @descripcion," +
                        "juzgado_o_tribunal = @juzgado_o_tribunal," +
                        "nombre =@nombre ," +
                        "id_empleado_responsable = @id_empleado_responsable" +
                        " WHERE id_auto = @id";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
               
                    comando.Parameters.AddWithValue("@id", auto.IdAuto);
                    comando.Parameters.AddWithValue("@id_cliente", auto.IdCliente);
                    comando.Parameters.AddWithValue("@numero_de_expediente", auto.NumeroDeExpediente);
                    comando.Parameters.AddWithValue("@descripcion", auto.DescripcionGeneral);
                    comando.Parameters.AddWithValue("@juzgado_o_tribunal", auto.JuzgadoOTribunal);
                    comando.Parameters.AddWithValue("@nombre", auto.Nombre);
                    comando.Parameters.AddWithValue("@id_empleado_responsable", auto.idResponsable);

                    comando.ExecuteNonQuery();
                }
            }catch (Exception) { throw; };
        }


        public void Borrar(int id) 
        {
            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {
                    string consulta = "DELETE from AUTO WHERE id_auto = @id";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();

                }
            }
            catch (Exception) { throw; }

        }

        public List<Auto> ObtenerTodos()
        {
            var listaDeAutos = new List<Auto>();
            string consulta = " SELECT id_auto,id_cliente,numero_de_expediente,descripcion,juzgado_o_tribunal,nombre,id_empleado_responsable FROM AUTO";

            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {

                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    SqlDataReader lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        Auto auto = new Auto();
                        auto.IdAuto = (int)lector["id_auto"];
                        auto.DescripcionGeneral = (string)lector["descripcion"];
                        auto.IdCliente = (int)lector["id_cliente"];
                        auto.JuzgadoOTribunal = (string)lector["juzgado_o_tribunal"];
                        auto.Nombre = (string)lector["nombre"];
                        auto.idResponsable = (int)lector["id_empleado_responsable"];
                        auto.NumeroDeExpediente = (string)lector["numero_de_expediente"];

                        listaDeAutos.Add(auto);

                    }
                    lector.Close();


                }
            }
            catch (Exception) { throw; }
            return listaDeAutos;


        }

        public List<Auto> ObtenerTodosPorIDUSER(int id)
        {
            var listaDeAutos = new List<Auto>();
            string consulta = " SELECT id_auto,id_cliente,numero_de_expediente,descripcion,juzgado_o_tribunal,nombre,id_empleado_responsable FROM AUTO WHERE id_empleado_responsable = @id";

            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {

                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@id", id);
                    SqlDataReader lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        Auto auto = new Auto();
                        auto.IdAuto = (int)lector["id_auto"];
                        auto.DescripcionGeneral = (string)lector["descripcion"];
                        auto.IdCliente = (int)lector["id_cliente"];
                        auto.JuzgadoOTribunal = (string)lector["juzgado_o_tribunal"];
                        auto.Nombre = (string)lector["nombre"];
                        auto.idResponsable = (int)lector["id_empleado_responsable"];
                        auto.NumeroDeExpediente = (string)lector["numero_de_expediente"];

                        listaDeAutos.Add(auto);

                    }
                    lector.Close();


                }
            }
            catch (Exception) { throw; }
            return listaDeAutos;


        }

    }
}
