using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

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

        public string RutaImagenperfil {  get; set;}

        public User(string user, string pass, bool usuario = false, string RutaImagenDefault = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSbMb-7jrS0YO3YQw2yvQcNVxVKJolZqdUx7Q&s") 
        {
            Usuario = user;
            Pass = pass;
            tipoUsuario = usuario ? TipoUsuario.ADMIN : TipoUsuario.USER;
            RutaImagenperfil = RutaImagenDefault;

        }

    }
}
