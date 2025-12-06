using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaDeGestionJuridico.Entidades;

namespace SistemaDeGestionJuridico.Entidades
{
    public class Auto : ICase
    {
        public int IdAuto { get; set; }
        public int IdCliente { get; set; }

        public string Nombre {  get; set; }
        public string NumeroDeExpediente { get; set; }

        public string JuzgadoOTribunal { get; set; }

        public string DescripcionGeneral {  get; set; }

        bool AutoActivo {  get; set; }

        public string Jurisdiccion { get; set; }


        public int idResponsable {  get; set; }



    }
}
