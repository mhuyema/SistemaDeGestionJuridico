using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeGestionJuridico.Datos
{
    public class AccesoDatos
    {

        public SqlConnection obtenerConexion () 
        {
            string sqlData = "SERVER =BENDER\\SQLEXPRESS;Database=SistemaJuridicoCoiman;Integrated Security=True;";
            SqlConnection linea = new SqlConnection(sqlData);
            linea.Open();
            return linea;
        }

        public void cerrarConexion(SqlConnection conexion) 
        {
            if (conexion != null && conexion.State == System.Data.ConnectionState.Open)
            {
                conexion.Close();
            }
        }

        
    }
}
