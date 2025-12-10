using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SistemaDeGestionJuridico.Datos;
using SistemaDeGestionJuridico.Entidades;
using SistemaDeGestionJuridico.Negocio;

namespace SistemaDeGestionJuridico
{
    public partial class Registrate : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void EnviarRegistro_Click(object sender, EventArgs e)
        {
            string email = emailIngresado.Text;
            string pass = passIngresada.Text;
            User usuario = new User(email,pass);
            UserRepository usuarioRepository = new UserRepository();
            usuarioRepository.Registrarusuario(usuario);
            Session.Add("usuario", usuario);
            Response.Redirect("MiProfile", false);



        }
    }
}