using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaDeGestionJuridico.Entidades;

namespace SistemaDeGestionJuridico.Datos
{
    public class UserRepository
    {
        public bool IniciarSesion(User Usuario)
        {

            try
            {


                using (var conexion = new AccesoDatos().obtenerConexion())
                {
                    string consulta = "SELECT usuario, pass FROM USUARIO WHERE usuario = @usuario AND pass = @pass";

                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@usuario", Usuario.Usuario);
                    comando.Parameters.AddWithValue("@pass", Usuario.Pass);

                    SqlDataReader lector = comando.ExecuteReader();
                    if (lector.Read())
                    {
                        return true;
                    }
                    else
                        return false;
                }

            }
            catch (Exception)
            { return false; }



        }


    
     public void Registrarusuario(User Usuario)
        {
            string consulta = "INSERT INTO USUARIO (usuario, pass) VALUES (@usuario, @pass)";
            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@usuario", Usuario.Usuario);
                    comando.Parameters.AddWithValue("@pass", Usuario.Pass);

                    comando.ExecuteNonQuery();


                }


            }
            catch (Exception) { throw; }
        }
    }
}