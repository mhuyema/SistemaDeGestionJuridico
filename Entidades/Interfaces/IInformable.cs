using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SistemaDeGestionJuridico.Entidades
{
    public interface Informable
    {
        int Id { get; }
        string Descripcion { get; }
    }
}