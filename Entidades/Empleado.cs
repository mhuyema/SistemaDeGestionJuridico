using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaDeGestionJuridico.Entidades;


namespace SistemaDeGestionJuridico.Entidades
{
    public class Empleado : Persona
    {
        public int Sueldo { get; set; }
        public Areas Area { get; set; }


        public ICategoria CategoriaEmpleado { get; set; }

        public int IdCategoria { get; set; }

        public int IdArea { get; set; }

        public int Iduser { get; set; }


        public string NombreArea
        {
            get
            {
                switch (this.IdArea)
                {
                    case 1: return "Recursos Humanos";
                    case 2: return "Administración"; 
                    case 3: return "Legales";
                    case 4: return "Marketing";
                    default: return "Desconocido (" + this.IdArea + ")";
                }
            }

        }
        public string CategoriaEmpleadoNombre
        {
            get
            {
                switch (this.IdCategoria)
                {
                    case 1: return "Junior";
                    case 2: return "Semi Senior"; 
                    case 3: return "Senior";
                    default: return "Desconocido (" + this.IdCategoria + ")";
                }
            }
        }
    }
}