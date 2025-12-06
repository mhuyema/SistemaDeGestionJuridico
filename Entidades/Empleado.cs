using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaDeGestionJuridico.Entidades;


namespace SistemaDeGestionJuridico.Entidades
{
    public class Empleado: Persona
    {
        int Sueldo {  get; set; }
        Areas Area {  get; set; }

        public ICategoria CategoriaEmpleado { get; set; }

        public int IdCategoria{get; set; }


    }
}
