using SistemaDeGestionJuridico.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeGestionJuridico.Entidades
{
    public class CategoriaSemiSenior : ICategoria
    {
        public string Nombre { get; set; }
        public int Sueldo { get; set; }

        public EstrategiaNombres NombreDeJerarquia { get; set; }

        public int IdCategoria { get; set; }

        public CategoriaSemiSenior() { }
    }
}
