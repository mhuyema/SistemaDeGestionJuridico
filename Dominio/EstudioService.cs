using SistemaDeGestionJuridico.Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaDeGestionJuridico.Entidades;

namespace SistemaDeGestionJuridico.Negocio
{
    public class EstudioService
    {

        public void GuardarMovimiento(Estudio nuevo)
        {
            EstudioRepository DB = new EstudioRepository();
            DB.Guardar(nuevo);
        }

        public List<Estudio> listarClientes()
        {
            EstudioRepository DB = new EstudioRepository();
            List<Estudio> EstudiosEnBase = DB.ObtenerTodos();

            return EstudiosEnBase;
        }
    }
}
