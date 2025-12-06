using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SistemaDeGestionJuridico.Entidades
{
    public partial class Legajo: Informable
    {
        public int IdLegajo {  get; set; }
        public string NombreLegajo { get;set; }
        public int IdClienteAsociado {  get; set; }
        public string DescripcionDelCaso { get; set; }

        public int Id => IdLegajo;
        public string Descripcion => DescripcionDelCaso;
    }
}