using SistemaDeGestionJuridico.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeGestionJuridico.Negocio
{
    public static class SeguridadService
    {
        static public bool EsAdmin(object usuario)
        {

            User Sesion = usuario != null ? (User)usuario : null;

            return Sesion.tipoUsuario == TipoUsuario.ADMIN ? true : false;

        }

        static public bool SesionActiva(object usuario)
        {

            User Sesion = usuario != null ? (User)usuario : null;
            if (Sesion != null)
            {
                return true;
            }
            else { return false; }
        }
    }
}
