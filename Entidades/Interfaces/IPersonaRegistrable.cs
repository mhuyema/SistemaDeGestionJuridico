using SistemaDeGestionJuridico.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeGestionJuridico.Entidades
{
    public interface IPersonaRegistrable
    {
         int Id { get; set; }
         string Email { get; set; }

         string Nombre { get; set; }
         string Apellido { get; set; }

         List<Informable> Casos { get; set; }
         Boolean ClienteActivo { get; set; }
    }
}
