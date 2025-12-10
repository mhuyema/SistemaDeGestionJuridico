using SistemaDeGestionJuridico.Datos;
using SistemaDeGestionJuridico.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeGestionJuridico.Negocio
{
    public class MovimientoService
    {


            public void GuardarMovimiento(Movimiento nuevo)
            {
                MovimientoRepository DB = new MovimientoRepository();
                DB.Guardar(nuevo);
            }

            public List<Movimiento> listarMovimientos()
            {
                MovimientoRepository DB = new MovimientoRepository();
                List<Movimiento> MovimientosEnBase = DB.ObtenerTodos();

                return MovimientosEnBase;
            }

        
    }

}
