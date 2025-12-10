using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeGestionJuridico.Entidades
{
    public enum TipoUsuario
    {
        USER = 1,
        ADMIN = 2,
    }
    public class User
    {

        public int Id { get; set; }
        public string Usuario { get; set; }
        public string Pass { get; set; }

        public TipoUsuario tipoUsuario {get; set;}

        public User(string user, string pass) 
        {
            Usuario = user;
            Pass = pass;


        }

    }
}
