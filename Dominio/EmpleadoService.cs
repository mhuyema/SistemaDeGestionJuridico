using SistemaDeGestionJuridico.Datos;
using SistemaDeGestionJuridico.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeGestionJuridico.Negocio
{
    public class EmpleadoService
    {
        public void GuardarEmpleado(Empleado nuevo)
        {
            EmpleadoRepository repository = new EmpleadoRepository();
            repository.Guardar(nuevo);
        }

        public List<Empleado> listarEmpleados()
        {
            EmpleadoRepository repository = new EmpleadoRepository();
            List<Empleado> EmpleadosEnBase = repository.ObtenerTodos();
            FabricaEmpleadosService fabric = new FabricaEmpleadosService();
            foreach (var empleado in EmpleadosEnBase) {
                fabric.CompletaDatos(empleado);
            
            }


            return EmpleadosEnBase;
        }

    }
}

