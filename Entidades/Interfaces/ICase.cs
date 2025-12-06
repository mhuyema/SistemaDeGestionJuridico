using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeGestionJuridico.Entidades
{
    public class ICase
    {
        int IdCliente { get; }
        string NumeroDeExpediente { get; }

        string JuzgadoOTribunal { get; set; }

        string DescripcionGeneral { get; set; }

    }
}
