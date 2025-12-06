using SistemaDeGestionJuridico.Datos;
using SistemaDeGestionJuridico.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeGestionJuridico.Negocio
{
    public class AutoService
    {


        public void GuardarMovimiento(Auto nuevo)
        {
            AutoRepository DB = new AutoRepository();
            DB.Guardar(nuevo);
        }

        public List<Auto> listarClientes()
        {
            AutoRepository DB = new AutoRepository();
            List<Auto> MovimientosEnBase = DB.ObtenerTodos();

            return MovimientosEnBase;
        }

    }
}
