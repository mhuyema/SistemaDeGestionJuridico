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
        public int Sueldo {  get; set; }
        public Areas Area {  get; set; }

        public ICategoria CategoriaEmpleado { get; set; }

        public int IdCategoria{get; set; }

        public int IdArea {  get; set; }

    }
}
