using SistemaDeGestionJuridico.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeGestionJuridico.Entidades
{
    public class Estudio
    {
        public int IdEstudio {  get; set; }

        public string Nombre {  get; set; }

        public int userManager {  get; set; }

        public List <ICase> Casos { get; set; }

        public List <IPersonaRegistrable> Clientes { get; set; }

        public List <IEmpleable>  Empleados { get; set; }

        public Estudio()
        {
            Casos = new List<ICase>();
            Clientes = new List<IPersonaRegistrable>();
            Empleados = new List<IEmpleable>();
        }

    }
}
