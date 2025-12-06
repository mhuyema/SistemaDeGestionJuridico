using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeGestionJuridico.Entidades
{

    public interface ICategoria 
    {
        int Sueldo { get; set; }
        EstrategiaNombres NombreDeJerarquia { get; set; }

        int IdCategoria {  get; set; }


    }
}
