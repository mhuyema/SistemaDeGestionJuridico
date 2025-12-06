using Entidades;
using SistemaDeGestionJuridico.Datos;
using SistemaDeGestionJuridico.Entidades;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;


namespace SistemaDeGestionJuridico.Datos
{

    public class PersonaRepository : IRepository<Persona>
    {
        public Persona Get(int id)
        {

            Persona persona = new Persona();

            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {
                    string consulta = "SELECT * from CLIENTES WHERE id = @id";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@id", id);
                    SqlDataReader lector = comando.ExecuteReader();
                    if (lector.Read())
                    {
                        {
                            persona.Id = (int)lector["id"];
                            persona.Email = (string)lector["email"];
                            persona.Telefono = Convert.ToInt32((string)lector["telefono"]);
                            persona.Direccion = (string)lector["direccion"];
                            persona.Nombre = (string)lector["nombre"];
                            persona.Apellido = (string)lector["apellido"];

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
            return persona;
        }


        public void Guardar(Persona nuevaPersona)
        {
            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {
                    SqlCommand comando = new SqlCommand("INSERT INTO CLIENTE (nombre, apellido,dni,direccion,telefono,fecha_alta,email) VALUES (@nombre, @apellido,@dni,@direccion,@telefono,@fecha_alta,@email)", conexion);

                    comando.Parameters.AddWithValue("@nombre", nuevaPersona.Nombre);
                    comando.Parameters.AddWithValue("@apellido", nuevaPersona.Apellido);
                    comando.Parameters.AddWithValue("@dni", nuevaPersona.Dni);
                    comando.Parameters.AddWithValue("@direccion", nuevaPersona.Direccion);
                    comando.Parameters.AddWithValue("@telefono", nuevaPersona.Telefono);
                    comando.Parameters.AddWithValue("@fecha_alta", nuevaPersona.FechaAlta);
                    comando.Parameters.AddWithValue("@email", nuevaPersona.Email);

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
                    string consulta = "DELETE from CLIENTE WHERE id = @id";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("id", id);
                    comando.ExecuteNonQuery();

                }
            }
            catch (Exception) { throw; }
        }

        public void Modificar(Persona valor)
        {

            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {
                    string consulta = "UPDATE CLIENTE SET nombre = @nombre, email = @email, telefono = @telefono, dni= @dni, apellido = @apellido, direccion = @direccion WHERE id = @id";
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@id", valor.Id);
                    comando.Parameters.AddWithValue("@nombre", valor.Nombre);
                    comando.Parameters.AddWithValue("@apellido", valor.Apellido);
                    comando.Parameters.AddWithValue("@dni", valor.Dni);
                    comando.Parameters.AddWithValue("@direccion", valor.Direccion);
                    comando.Parameters.AddWithValue("@telefono", valor.Telefono);
                    comando.Parameters.AddWithValue("@email", valor.Email);

                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception) { throw; }


        }

        

        public List<Persona> ObtenerTodos()
        {
            var listaDePersonas = new List<Persona>();
            string consulta = " SELECT id, nombre, apellido,direccion,telefono,email FROM CLIENTE";

            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {

                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    SqlDataReader lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        Persona persona = new Persona();
                        persona.Id = (int)lector["id"];
                        persona.Email = (string)lector["email"];
                        persona.Telefono = Convert.ToInt32((string)lector["telefono"]);
                        persona.Direccion = (string)lector["direccion"];
                        persona.Nombre = (string)lector["nombre"];
                        persona.Apellido = (string)lector["apellido"];
                        listaDePersonas.Add(persona);

                    }
                    lector.Close();


                }
            }
            catch (Exception) { throw; }
            return listaDePersonas;


        }

    }
}






