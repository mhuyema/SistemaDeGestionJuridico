using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeGestionJuridico.Entidades
{
    public class Movimiento
    {
        public int IdMovimiento { get; set; }
        public int IdAuto { get; set; }

        public string Descripcion { get; set; }

        public DateTime Fecha { get; set; }

        public string TipoDeMovimiento { get; set; }


        //patron state para los cambios de movimiento de la clase segun la etapa del proceso donde este.

    }
}
