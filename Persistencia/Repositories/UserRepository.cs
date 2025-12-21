using SistemaDeGestionJuridico.Entidades;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
                    string consulta = "SELECT usuario, pass, tipoUser,id, rutaImagenPerfil FROM USUARIO WHERE usuario = @usuario AND pass = @pass";

                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@usuario", Usuario.Usuario);
                    comando.Parameters.AddWithValue("@pass", Usuario.Pass);

                    SqlDataReader lector = comando.ExecuteReader();
                    if (lector.Read())
                    {
                        Usuario.tipoUsuario = (TipoUsuario)Convert.ToInt32(lector["tipoUser"]);
                        Usuario.Id = (int)lector["id"];
                        if (!lector.IsDBNull(lector.GetOrdinal("rutaImagenPerfil")))
                        {
                            Usuario.RutaImagenperfil = (string)lector["rutaImagenPerfil"];
                        }
                        else
                        {
                            Usuario.RutaImagenperfil = "/images/default_profile.png";
                        }
                        return true;
                    }
                    else
                        return false;
                }

            }
            catch (Exception)
            { return false; }



        }

        public bool ExisteEmail(string email)
        {
            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                using (var comando = new SqlCommand("SELECT 1 FROM USUARIO WHERE usuario = @usuario", conexion))
                {
                    comando.Parameters.Add("@usuario", SqlDbType.VarChar).Value = email;

                    object resultado = comando.ExecuteScalar();
                    return resultado != null;  // Si devuelve algo → existe
                }
            }
            catch (Exception)
            {
                // Loguealo si querés, pero NO mientas devolviendo false
                throw;
            }


        }




        public int Registrarusuario(User Usuario)
        {

            string consulta = "INSERT INTO USUARIO (usuario, pass, tipoUser) VALUES (@usuario, @pass, @tipoUsuario); SELECT SCOPE_IDENTITY()";
            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@usuario", Usuario.Usuario);
                    comando.Parameters.AddWithValue("@pass", Usuario.Pass);
                    comando.Parameters.AddWithValue("@tipoUsuario", Usuario.tipoUsuario);

                    int idGenerado = Convert.ToInt32(comando.ExecuteScalar());

                    return idGenerado;
                }


            }
            catch (Exception) { throw; }
        }

        public void actualizarImagenPerfil(User usuario)
        {
            string consulta = "UPDATE USUARIO SET rutaImagenPerfil = @imagenPerfilURL WHERE Id = @id";
            try
            {
                using (var conexion = new AccesoDatos().obtenerConexion())
                {
                    SqlCommand comando = new SqlCommand(consulta, conexion);
                    comando.Parameters.AddWithValue("@id", usuario.Id);
                    comando.Parameters.AddWithValue("@imagenPerfilURL", usuario.RutaImagenperfil);
                    comando.ExecuteNonQuery();

                }
            }
            catch (Exception) { throw; }
        }

    }
}