using SistemaDeGestionJuridico.Entidades;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeGestionJuridico.Entidades
{
    public class IEmpleable
    {
        public int Sueldo { get; set; }
        public string NombreCategoria {  get; set; }

        public Areas AreaLaboral {  get; set; }




    }
}
