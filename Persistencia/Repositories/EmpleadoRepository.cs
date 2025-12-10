using SistemaDeGestionJuridico.Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaDeGestionJuridico.Entidades;
using System.Dynamic;
using System.Data.SqlClient;

namespace SistemaDeGestionJuridico.Entidades
{
    public class EmpleadoRepository : IRepository<Empleado>
    {
        public Empleado Get(int Id)
        {
            try
            {
                using(var conexion = new AccesoDatos().obtenerConexion()) 
                {
                    string consulta1 = "SELECT * FROM EMPLEADO WHERE id_empleado = @id";
                    SqlCommand comando = new SqlCommand(consulta1,conexion);
                    SqlDataReader lector = comando.ExecuteReader();
                    lector.Read();
                    Empleado empleado = new Empleado();
                    empleado.Id = (int)lector["id"];
                    empleado.Email= (string)lector["email"];
                    empleado.Direccion = (string)lector["direccion"];
                    empleado.Telefono = Convert.ToInt32((string)lector["telefono"]);
                    empleado.Nombre = (string)lector["nombre"];
                    empleado.Apellido = (string)lector["apellido"];
                    empleado.Dni = (int)lector["dni"];
                    empleado.FechaAlta=(DateTime)lector["fecha_alta"];
                    empleado.IdCategoria=(int)lector["id_categoria"];

                    return empleado;
                }
            }

            catch (Exception) { throw; }
        }






        public void Guardar(Empleado Empleado) 
        {

            try { 
                using (var conexion = new AccesoDatos().obtenerConexion()) 
                {
                    string consulta = "INSERT INTO EMPLEADO(email,direccion,telefono,nombre,apellido,dni,fecha_alta, id_categoria,, id_area)" +
                        "VALUES(@email,@direccion,@telefono,@nombre,@apellido,@dni,@fecha_alta, @id_categoria,@id_area)";
                    SqlCommand comando = new SqlCommand(consulta,conexion);
                    comando.Parameters.AddWithValue("@email", Empleado.Email);
                    comando.Parameters.AddWithValue("@direccion", Empleado.Direccion);
                    comando.Parameters.AddWithValue("@telefono", Empleado.Telefono);
                    comando.Parameters.AddWithValue("@nombre", Empleado.Nombre);
                    comando.Parameters.AddWithValue("@apellido", Empleado.Apellido);
                    comando.Parameters.AddWithValue("@dni", Empleado.Dni);
                    comando.Parameters.AddWithValue("@fecha_alta", Empleado.FechaAlta);
                    comando.Parameters.AddWithValue("@id_categoria", Empleado.IdCategoria);
                    comando.Parameters.AddWithValue("@id_area", Empleado.IdArea);

                    comando.ExecuteNonQuery();
                }
                
            
            
            
            
            } catch
                (Exception) { throw; }
        }

        public void Borrar(int Id)
        {
            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion()) 
                {
                    string consulta = "DELETE FROM EMPLEADO WHERE id_empleado = @id";
                    SqlCommand comando = new SqlCommand(consulta,conexion);
                    comando.Parameters.AddWithValue("@id", Id);
                    comando.ExecuteNonQuery();
                }


            }
            catch(Exception) { throw; }

        }

        public void Modificar (Empleado Empleado)
        {
            try 
            {
                using (var conexion = new AccesoDatos().obtenerConexion()) 
                {
                    string consulta = "UPDATE EMPLEADO SET " +
                        "email= @email" +
                        ",direccion = @direccion," +
                        "telefono = @telefono," +
                        "nombre = @nombre" +
                        ",apellido = @apellido," +
                        "dni =@dni," +
                        "fecha_alta = @fecha_alta," +
                        " id_categoria = @id_categoria " +
                        "id_area = @id_area"+
                        "WHERE id_empleado = @id";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@id", Empleado.Id);
                    comando.Parameters.AddWithValue("@email", Empleado.Email);
                    comando.Parameters.AddWithValue("@direccion", Empleado.Direccion);
                    comando.Parameters.AddWithValue("@telefono", Empleado.Telefono);
                    comando.Parameters.AddWithValue("@nombre", Empleado.Nombre);
                    comando.Parameters.AddWithValue("@apellido", Empleado.Apellido);
                    comando.Parameters.AddWithValue("@dni", Empleado.Dni);
                    comando.Parameters.AddWithValue("@fecha_alta", Empleado.FechaAlta);
                    comando.Parameters.AddWithValue("@id_categoria", Empleado.IdCategoria);
                    comando.Parameters.AddWithValue("@id_area", Empleado.IdArea);
                    comando.ExecuteNonQuery();



                }
            }
            catch (Exception) { throw; }


        
        
        
        
        
        
        
        }

        public List<Empleado> ObtenerTodos()
        {
            var listaDeEmpleados = new List<Empleado>();
            string consulta = " SELECT email,direccion,telefono,nombre,apellido,dni,fecha_alta, id_categoria, id_area FROM EMPLEADO";

            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {

                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    SqlDataReader lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        Empleado empleado= new Empleado();
                        empleado.Id = (int)lector["id_empleado"];
                        empleado.Email = (string)lector["email"];
                        empleado.Telefono = Convert.ToInt32((string)lector["telefono"]);
                        empleado.Direccion = (string)lector["direccion"];
                        empleado.Nombre = (string)lector["nombre"];
                        empleado.Apellido = (string)lector["apellido"];
                        empleado.Dni = (int)lector["dni"];
                        empleado.FechaAlta = (DateTime)lector["fecha_alta"];
                        empleado.IdCategoria = (int)lector["id_categoria"];
                        listaDeEmpleados.Add(empleado);

                    }
                    lector.Close();


                }
            }
            catch (Exception) { throw; }
            return listaDeEmpleados;
        }
    }
}
