using SistemaDeGestionJuridico.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Entidades
{
    public class Cliente: Persona ,IPersonaRegistrable
    {
        public Boolean ClienteActivo { get; set; }

        public string ReferenciaDeAcercamiento { get; set; }
    }
}
